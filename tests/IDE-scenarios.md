# Manual IDE checks

`|` marks the caret. Invoke Basic Completion from the menu, then press Tab. Repeat using the configured keyboard shortcut.

| Scenario | Declaration / caret position | Expected first suggestion |
|---|---|---|
| Record | `record R(int First, string Second); new R(\|)` | `First: ` |
| Primary constructor | `class C(int First, string Second) {} new C(\|)` | `First: ` |
| Named argument | `new R(First: 1, \|)` | `Second: ` |
| Positional argument | `new R(1, \|)` | `Second: ` |
| Out of order | `new R(Second: "x", \|)` | `First: ` |
| Multiline | Newline after `(` or a comma | Same name followed by `: ` |
| All parameters supplied | `new R(1, "x", \|)` | Standard completion |
| Inside a value | `new R(First: \|)` | Standard completion |
| Existing value on the right | `new R(\|1, "x")` | Standard completion |
| Ambiguous overloads | `class O { public O(int A) {} public O(string B) {} } new O(\|)` | Standard completion |
| Unique candidate | `class O { public O(int A, int B) {} public O(string A, string C) {} } new O(1, \|)` | `B: ` if the SDK finds a unique applicable constructor |
| Nested value | `new R(GetValue(1, \|), "x")` | Standard completion |
| Regular method | `Method(\|)` | Standard completion |

Also check **Fill all arguments**, Undo, preservation of existing values, caret placement after the first `: `, macOS Control+Space → Tab, and alternative keymaps.
