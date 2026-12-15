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
using JetBrains.Util;
using NUnit.Framework;
[assembly: Apartment(ApartmentState.STA)]
namespace Integration;
[ZoneDefinition] public class TestsZone : ITestsEnvZone, IRequire<PsiFeatureTestZone> {}
[ZoneMarker] public class ZoneMarker : IRequire<TestsZone> {}
[SetUpFixture] public class Environment : ExtensionTestEnvironmentAssembly<TestsZone> {}
[TestFixture] public class CompletionTests : CodeCompletionTestBase
{
 protected override CodeCompletionTestType TestType => CodeCompletionTestType.Action;
 protected override string RelativeTestDataPath => "";
 [TestCase("Record.cs")] [TestCase("Unclosed.cs")] public void Record(string file) { Assert.That(typeof(ConstructorArgumentNames.NextConstructorArgument).Assembly, Is.Not.Null); DoTestFiles(file); }
 protected override void ExecuteCodeCompletion(Suffix suffix, CodeCompletionType type, ITextControl control, IntellisenseManager manager, bool automatic, IContextBoundSettingsStore settings)
 {
  var parameters = new CodeCompletionParameters(CodeCompletionType.BasicCompletion) { IsAutomaticCompletion = false };
  var result = GetCompletionResult(control, manager, parameters, Sorting, out var filtered, settings);
  Assert.That(result, Is.Not.Null);
  var items = filtered.MatchedAndSortedItems.Select(i => i.LookupItem).ToArray();
  Assert.That(items.Select(i => i.DisplayName.Text).ToArray(), Is.EqualTo(new[]{"Param1: "}));
  DoCompletionAction(control, result, false, Suffix.Empty, items, "Param1: ");
  Assert.That(control.Document.GetText(), Does.Contain("new TestRecord(Param1: "));
 }
}
