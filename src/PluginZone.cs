using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.ReSharper.Feature.Services;
using JetBrains.ReSharper.Psi.CSharp;

namespace ConstructorArgumentNames;

[ZoneMarker]
public sealed class ZoneMarker : IRequire<ILanguageCSharpZone>, IRequire<ICodeEditingZone> { }
