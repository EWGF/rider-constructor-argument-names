using System.Linq;
using JetBrains.Application.Parts;
using JetBrains.ReSharper.Feature.Services.CSharp.CodeCompletion.Infrastructure;
using JetBrains.ReSharper.Feature.Services.CodeCompletion;
using JetBrains.ReSharper.Feature.Services.CodeCompletion.Infrastructure;
using JetBrains.ReSharper.Feature.Services.CodeCompletion.Infrastructure.LookupItems;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.CSharp.ExpectedTypes;
using JetBrains.ReSharper.Psi.CSharp.Tree;
using JetBrains.ReSharper.Psi.Tree;
using JetBrains.TextControl;
using JetBrains.ReSharper.Feature.Services.CodeCompletion.Infrastructure.LookupItems.Impl;
using JetBrains.ReSharper.Feature.Services.Lookup;

namespace ConstructorArgumentNames;

// Participates in Basic Completion itself; no key bindings or action replacement.
[Language(typeof(CSharpLanguage), Instantiation.DemandAnyThreadSafe)]
public sealed class NextConstructorArgument : ItemsProviderOfSpecificContext<CSharpCodeCompletionContext>
{
    public override bool IsFinal => true;
    protected override bool IsAvailable(CSharpCodeCompletionContext context) =>
        context.BasicContext.CodeCompletionType == CodeCompletionType.BasicCompletion && !context.IsQualified;

    protected override void TransformItems(CSharpCodeCompletionContext context, IItemsCollector collector)
    {
        var parameter = FindParameter(context);
        if (parameter == null) return;
        var item = new ArgumentNameItem(ArgumentSlot.Label(parameter.ShortName));
        item.InitializeRanges(context.CompletionRanges, context.BasicContext);
        collector.Clear();
        collector.Add(item);
    }

    private static IParameter FindParameter(CSharpCodeCompletionContext context)
    {
        var argument = CSharpArgumentNavigator.GetByValue(ReferenceExpressionNavigator.GetByNameIdentifier(
            context.TerminatedContext.TreeNode as ICSharpIdentifier));
        if (argument == null || argument.IsNamedArgument || argument.Mode != null) return null;
        var creation = CSharpArgumentsOwnerNavigator.GetByArgument(argument) as IObjectCreationExpression;
        if (creation == null || creation.LPar == null || creation.RPar == null) return null;
        var caret = context.BasicContext.TextControl.Caret.Offset();
        var text = context.BasicContext.TextControl.Document.GetText();
        var bounds = creation.Delimiters.Concat(new[] { creation.LPar, creation.RPar })
            .Select(t => context.TerminatedContext.ToDocumentRange(t.GetTreeTextRange()))
            .Where(r => r.IsValid()).ToArray();
        var left = bounds.Where(r => r.TextRange.EndOffset <= caret)
            .OrderByDescending(r => r.TextRange.EndOffset).FirstOrDefault();
        var right = bounds.Where(r => r.TextRange.StartOffset >= caret)
            .OrderBy(r => r.TextRange.StartOffset).FirstOrDefault();
        if (!left.IsValid() || !right.IsValid()) return null;
        if (!ArgumentSlot.IsEmpty(text, left.TextRange.EndOffset, caret, right.TextRange.StartOffset)) return null;
        var invocation = argument.Invocation;
        if (invocation == null) return null;
        var strategy = new InvocationCandidatesStrategy(ProcessInvocationArgs.UP_TO, ProcessInvocationArgs.UP_TO, false);
        var candidates = new InvocationCandidatesEngine(invocation, invocation.Arguments.IndexOf(argument), strategy)
            .ApplicableCandidates.Where(c => c.Element is IConstructor).ToArray();
        if (candidates.Length != 1) return null;
        var candidate = candidates[0];
        var used = creation.Arguments.Where(a => a != argument)
            .Select(a => candidate.MatchingParameter(a)?.Element).ToArray();
        if (used.Any(p => p == null)) return null;
        return ArgumentSlot.FirstUnused(candidate.Element.Parameters, used);
    }

    private sealed class ArgumentNameItem : TextLookupItem
    {
        public ArgumentNameItem(string text) : base(text) { DisableFormatter = true; }
        public override bool AcceptIfOnlyMatched(LookupItemAcceptanceContext context) => false;
    }
}
