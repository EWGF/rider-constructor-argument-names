# Constructor Argument Names

A **JetBrains Rider 2024.1+** plugin that completes C# constructor argument names.

Invoke **Basic Completion** in an empty argument and press **Tab** to insert the next available parameter name followed by `: `. Enter the value yourself.

Choose **Fill all arguments** to insert all remaining names on separate lines, with empty values and the caret at the first value.

```csharp
public record MyRecord(int First, string Second);

new MyRecord(/* Basic Completion → Tab */);
// → new MyRecord(First: );

new MyRecord(First: 1, /* Basic Completion → Tab */);
// → new MyRecord(First: 1, Second: );
```

## Installation

1. [Download the plugin ZIP](https://github.com/EWGF/rider-constructor-argument-names/raw/refs/heads/main/dist/ConstructorArgumentNames-0.1.5.zip).
2. In Rider, open **Settings → Plugins → ⚙ → Install Plugin from Disk…**.
3. Select the ZIP and restart Rider.

Use your existing shortcut for **Basic Completion**, then **Tab**.
