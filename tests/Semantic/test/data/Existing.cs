class C {
 void M() { var a = new TestRecord(Param2: "existing", {caret}); }
}
public sealed record TestRecord(string Param1, string Param2, string Param3);
