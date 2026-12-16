using System.Collections.Generic;
using System.Linq;

namespace ConstructorArgumentNames;

public static class ArgumentSlot
{
    public static T FirstUnused<T>(IEnumerable<T> parameters, IEnumerable<T> used) where T : class =>
        parameters.FirstOrDefault(p => !used.Contains(p));

    public static string Label(string name) => name + ": ";

    public sealed class AllInsertion
    {
        public string Text { get; set; }
        public int FirstValueOffset { get; set; }
    }

    public static AllInsertion AllLabels(IEnumerable<string> names, string document, int caret)
    {
        var labels = names.Select(Label).ToArray();
        var lineStart = caret;
        while (lineStart > 0 && document[lineStart - 1] != '\n' && document[lineStart - 1] != '\r') lineStart--;
        var indentEnd = lineStart;
        while (indentEnd < caret && (document[indentEnd] == ' ' || document[indentEnd] == '\t')) indentEnd++;
        var indent = document.Substring(lineStart, indentEnd - lineStart);
        var newline = document.Contains("\r\n") ? "\r\n" : "\n";
        var onEmptyLine = indentEnd == caret;
        var argumentIndent = onEmptyLine ? indent : indent + (indent.Contains("\t") ? "\t" : "    ");
        var prefix = onEmptyLine ? "" : newline + argumentIndent;
        return new AllInsertion
        {
            Text = prefix + string.Join("," + newline + argumentIndent, labels) + newline + indent,
            FirstValueOffset = prefix.Length + labels[0].Length
        };
    }
    public static bool IsEmpty(string text, int start, int caret, int end, bool allowUnclosed = false)
    {
        if (start < 1 || start > caret || caret > end || end > text.Length) return false;
        if (text[start - 1] != '(' && text[start - 1] != ',') return false;
        if (end == text.Length) { if (!allowUnclosed) return false; }
        else if (text[end] != ')' && text[end] != ',' && !(allowUnclosed && (text[end] == ';' || text[end] == '}'))) return false;
        for (var i = start; i < end; i++) if (!char.IsWhiteSpace(text[i])) return false;
        return true;
    }
}
