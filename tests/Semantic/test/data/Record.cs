class C {
 void M() { var a = new TestRecord({caret}); }
}
public sealed record TestRecord(string Param1, string Param2);
