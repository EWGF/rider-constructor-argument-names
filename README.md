# Constructor Argument Names

Плагин для **JetBrains Rider 2024.1 и новее**, который дополняет имена аргументов конструктора в C#.

Вызовите **Basic Completion** в пустом аргументе и нажмите **Tab** — плагин вставит имя следующего свободного параметра с двоеточием и пробелом. Значение вводите сами.

```csharp
public record MyRecord(int First, string Second);

new MyRecord(/* Basic Completion → Tab */);
// → new MyRecord(First: );

new MyRecord(First: 1, /* Basic Completion → Tab */);
// → new MyRecord(First: 1, Second: );
```

## Установка

1. [Скачайте ZIP плагина](https://github.com/EWGF/rider-constructor-argument-names/raw/refs/heads/main/dist/ConstructorArgumentNames-0.1.1.zip).
2. В Rider откройте **Settings → Plugins → ⚙ → Install Plugin from Disk…**.
3. Выберите ZIP и перезапустите Rider.

Готово. Используйте своё сочетание для **Basic Completion**, затем **Tab**.
