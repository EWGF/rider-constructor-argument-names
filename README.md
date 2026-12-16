# Constructor Argument Names

A **JetBrains Rider 2024.1+** plugin that completes C# constructor argument names.

Invoke **Basic Completion**, select an option, and press **Tab**.

Example record:

```csharp
public sealed record UserRecord(
  string Name,
  string Surname,
  int Age,
  int Weight,
  string PhoneNumber);
```

**One argument at a time**

Insert the next available parameter name, then enter its value yourself.

![Complete one argument at a time](docs/demos/singleargs.gif)

**All arguments at once**

Choose **Fill all arguments** to insert all remaining names on separate lines, leaving values empty.

![Fill all remaining arguments](docs/demos/allargs.gif)

## Installation

1. [Download the plugin ZIP](https://github.com/EWGF/rider-constructor-argument-names/raw/refs/heads/main/dist/ConstructorArgumentNames-0.1.5.zip).
2. In Rider, open **Settings → Plugins → ⚙ → Install Plugin from Disk…**.
3. Select the ZIP and restart Rider.

Use your existing shortcut for **Basic Completion**, then **Tab**.
