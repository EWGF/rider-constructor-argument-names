using System.Linq;
using System.Threading;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Settings;
using JetBrains.ReSharper.TestFramework;
using JetBrains.ReSharper.FeaturesTestFramework.Completion;
using JetBrains.ReSharper.Feature.Services.CodeCompletion;
using JetBrains.ReSharper.Feature.Services.CodeCompletion.Infrastructure;
using JetBrains.ReSharper.Feature.Services.Lookup;
using JetBrains.TestFramework;
using JetBrains.TestFramework.Application.Zones;
using JetBrains.TextControl;
using NUnit.Framework;

[assembly: Apartment(ApartmentState.STA)]
namespace Integration;

[ZoneDefinition] public class TestsZone : ITestsEnvZone, IRequire<PsiFeatureTestZone> {}
[ZoneMarker] public class ZoneMarker : IRequire<TestsZone> {}
[SetUpFixture] public class Environment : ExtensionTestEnvironmentAssembly<TestsZone> {}

[TestFixture]
public class CompletionTests : CodeCompletionTestBase
{
    private bool fillAll;
    private bool hasExisting;
    protected override CodeCompletionTestType TestType => CodeCompletionTestType.Action;
    protected override string RelativeTestDataPath => "";

    [TestCase("Record.cs", false)]
    [TestCase("Unclosed.cs", false)]
    [TestCase("Record.cs", true)]
    [TestCase("Unclosed.cs", true)]
    [TestCase("Existing.cs", true)]
    public void Record(string file, bool all)
    {
        Assert.That(typeof(ConstructorArgumentNames.NextConstructorArgument).Assembly, Is.Not.Null);
        fillAll = all;
        hasExisting = file == "Existing.cs";
        DoTestFiles(file);
    }

    protected override void ExecuteCodeCompletion(Suffix suffix, CodeCompletionType type, ITextControl control,
        IntellisenseManager manager, bool automatic, IContextBoundSettingsStore settings)
    {
        var parameters = new CodeCompletionParameters(CodeCompletionType.BasicCompletion) { IsAutomaticCompletion = false };
        var result = GetCompletionResult(control, manager, parameters, Sorting, out var filtered, settings);
        Assert.That(result, Is.Not.Null);
        var items = filtered.MatchedAndSortedItems.Select(i => i.LookupItem).ToArray();
        Assert.That(items.Select(i => i.DisplayName.Text).ToArray(), Is.EqualTo(new[]{"Param1: ", "Fill all arguments"}));
        DoCompletionAction(control, result, false, Suffix.Empty, items, fillAll ? "Fill all arguments" : "Param1: ");
        var text = control.Document.GetText().Replace("\r\n", "\n");
        if (!fillAll)
        {
            Assert.That(text, Does.Contain("new TestRecord(Param1: "));
            return;
        }
        Assert.That(text, Does.Contain("Param1: ,\n"));
        Assert.That(text, Does.Contain(hasExisting ? "Param3: \n" : "Param2: \n"));
        Assert.That(control.Caret.Offset(), Is.EqualTo(control.Document.GetText().IndexOf("Param1: ") + "Param1: ".Length));
        if (hasExisting)
        {
            Assert.That(text, Does.Contain("Param2: \"existing\""));
            Assert.That(text.Split(new[]{"Param2:"}, System.StringSplitOptions.None).Length, Is.EqualTo(2));
        }
    }
}
