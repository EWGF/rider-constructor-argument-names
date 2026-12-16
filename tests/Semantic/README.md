# Semantic tests

Run the actual ReSharper 2026.2.3 completion engine and check both menu entries and insertion through standard completion. Scenarios cover single and bulk insertion, closed and unclosed record constructor calls, preservation of existing named arguments, and caret placement.

Requires Windows, .NET SDK 10, and .NET Desktop Runtime 9:

```powershell
dotnet build src/ConstructorArgumentNames.csproj -c Release
dotnet run --project tests/Semantic/Semantic.csproj -c Release --arch x64 -- --noresult --workers=0
```

These tests run the semantic engine without an IDE window. Five scenarios have passed through NUnitLite.
