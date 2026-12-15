public static class Program { public static int Main(string[] args) => new NUnitLite.AutoRun(typeof(Integration.CompletionTests).Assembly).Execute(args); }
