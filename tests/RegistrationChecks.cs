using System;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

public static class RegistrationChecks
{
    // Inspect the packaged assembly without loading a second version of the Rider SDK.
    public static void Verify(string assemblyPath)
    {
        using var stream = File.OpenRead(assemblyPath);
        using var pe = new PEReader(stream);
        var metadata = pe.GetMetadataReader();
        var types = metadata.TypeDefinitions.Select(metadata.GetTypeDefinition).ToArray();
        var provider = types.Single(t => metadata.GetString(t.Name) == "NextConstructorArgument");
        var markers = types.Where(t => metadata.GetString(t.Name) == "ZoneMarker" &&
            metadata.GetString(t.Namespace) == metadata.GetString(provider.Namespace)).ToArray();
        if (markers.Length != 1) throw new Exception("Completion provider has no activation ZoneMarker in its namespace.");
        var marker = markers[0];
        var hasZoneAttribute = marker.GetCustomAttributes().Any(handle =>
        {
            var attribute = metadata.GetCustomAttribute(handle);
            if (attribute.Constructor.Kind != HandleKind.MemberReference) return false;
            var constructor = metadata.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
            if (constructor.Parent.Kind != HandleKind.TypeReference) return false;
            var type = metadata.GetTypeReference((TypeReferenceHandle)constructor.Parent);
            return metadata.GetString(type.Name) == "ZoneMarkerAttribute";
        });
        if (!hasZoneAttribute || marker.GetInterfaceImplementations().Count == 0)
            throw new Exception("ZoneMarker does not declare activation requirements.");
        Console.WriteLine("PASS compiled completion provider has an activation ZoneMarker");
    }
}
