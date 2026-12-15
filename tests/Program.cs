using System;
using ConstructorArgumentNames;

var passed = 0;
void Check(string name, bool value) { if (!value) throw new Exception(name); Console.WriteLine("PASS " + name); passed++; }
Check("empty record argument", ArgumentSlot.IsEmpty("new R()", 6, 6, 6));
Check("whitespace after open parenthesis", ArgumentSlot.IsEmpty("new R(  )", 6, 7, 8));
Check("multiline", ArgumentSlot.IsEmpty("new R(\n    )", 6, 10, 11));
Check("after positional value", ArgumentSlot.IsEmpty("new R(1, )", 8, 9, 9));
Check("after named value", ArgumentSlot.IsEmpty("new R(First: 1, )", 15, 16, 16));
Check("before existing next named argument", ArgumentSlot.IsEmpty("new R( , Second: 2)", 6, 7, 7));
Check("inside value", !ArgumentSlot.IsEmpty("new R(123)", 6, 7, 9));
Check("before existing value", !ArgumentSlot.IsEmpty("new R(123)", 6, 6, 9));
Check("inside string", !ArgumentSlot.IsEmpty("new R(\"abc\")", 6, 8, 11));
Check("comment is not empty", !ArgumentSlot.IsEmpty("new R(/*x*/)", 6, 6, 11));
Check("outside argument", !ArgumentSlot.IsEmpty("var x = 1;", 1, 1, 2));
Check("invalid offsets", !ArgumentSlot.IsEmpty("()", -1, 0, 1));
var first = new object(); var second = new object(); var third = new object();
var parameters = new[] { first, second, third };
Check("declaration order", ArgumentSlot.FirstUnused(parameters, Array.Empty<object>()) == first);
Check("positional binding consumed", ArgumentSlot.FirstUnused(parameters, new[] { first }) == second);
Check("out of order named binding consumed", ArgumentSlot.FirstUnused(parameters, new[] { second }) == first);
Check("mixed bindings consumed", ArgumentSlot.FirstUnused(parameters, new[] { second, first }) == third);
Check("exhausted", ArgumentSlot.FirstUnused(parameters, parameters) == null);
Check("no parameters", ArgumentSlot.FirstUnused(Array.Empty<object>(), Array.Empty<object>()) == null);
Check("exact label", ArgumentSlot.Label("First") == "First: ");
if (args.Length != 0) RegistrationChecks.Verify(args[0]);
Console.WriteLine($"{passed} checks passed. These checks do not start Rider or its semantic engine.");
