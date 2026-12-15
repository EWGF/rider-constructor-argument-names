# Семантические проверки

Запускают настоящий completion-движок ReSharper 2026.2.3, проверяют единственный пункт `Param1: ` и вставку через стандартный механизм completion. Сценарии: закрытый и незакрытый вызов конструктора record.

Windows, .NET SDK 10 и .NET Desktop Runtime 9:

```powershell
dotnet build src/ConstructorArgumentNames.csproj -c Release
dotnet run --project tests/Semantic/Semantic.csproj -c Release --arch x64 -- --noresult --workers=0
```

Это проверка семантического движка без окна IDE. В среде разработки оба сценария успешно выполнены через NUnitLite.
