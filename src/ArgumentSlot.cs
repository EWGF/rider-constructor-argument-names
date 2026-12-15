using System.Collections.Generic;
using System.Linq;

namespace ConstructorArgumentNames;

public static class ArgumentSlot
{
    public static T FirstUnused<T>(IEnumerable<T> parameters, IEnumerable<T> used) where T : class =>
        parameters.FirstOrDefault(p => !used.Contains(p));

    public static string Label(string name) => name + ": ";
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
