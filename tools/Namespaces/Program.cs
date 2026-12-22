// Writes namespaces.json: the public types and extension methods in every namespace that the
// guide's code uses. build.py needs it to show, above a code block, the using lines that the
// block needs. Run it after using a new namespace or updating a library:
//
//     python3 tools/verify.py
//     dotnet run --project tools/Namespaces
//
// It reads the files of the libraries, which verify.py has restored, without loading them.
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

string root = Directory.GetCurrentDirectory();
while (!File.Exists(Path.Combine(root, "build.py")))
    root = Path.GetDirectoryName(root) ?? throw new Exception("Run this inside the guide's folder.");

// The namespaces in the using lines of all examples and games.
var names = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
foreach (string folder in new[] { "snippets", "projects" })
{
    foreach (string file in Directory.EnumerateFiles(Path.Combine(root, folder), "*.cs", SearchOption.AllDirectories))
    {
        if (file.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
            continue;
        foreach (Match m in Regex.Matches(File.ReadAllText(file), @"^\s*using ([A-Za-z_][\w.]*);", RegexOptions.Multiline))
            names.TryAdd(m.Groups[1].Value, new SortedSet<string>(StringComparer.Ordinal));
    }
}

// The libraries' files: NuGet lists them for each project that verify.py made.
var libraries = new SortedSet<string>(StringComparer.Ordinal);
foreach (string assets in Directory.EnumerateFiles(Path.Combine(root, "verify"), "project.assets.json", SearchOption.AllDirectories))
{
    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(assets));
    JsonElement json = document.RootElement;
    string[] folders = json.GetProperty("packageFolders").EnumerateObject().Select(f => f.Name).ToArray();
    foreach (JsonProperty package in json.GetProperty("targets").EnumerateObject().SelectMany(t => t.Value.EnumerateObject()))
    {
        if (!package.Value.TryGetProperty("compile", out JsonElement files))
            continue;
        string path = json.GetProperty("libraries").GetProperty(package.Name).GetProperty("path").GetString()!;
        foreach (JsonProperty file in files.EnumerateObject().Where(f => f.Name.EndsWith(".dll")))
            libraries.Add(folders.Select(f => Path.Combine(f, path, file.Name)).First(File.Exists));
    }
}
// .NET itself: the runtime that this program is using.
libraries.UnionWith(Directory.EnumerateFiles(RuntimeEnvironment.GetRuntimeDirectory(), "System*.dll"));

foreach (string library in libraries)
{
    using var file = new PEReader(File.OpenRead(library));
    if (!file.HasMetadata)
        continue;
    MetadataReader reader = file.GetMetadataReader();
    foreach (TypeDefinition type in reader.TypeDefinitions.Select(reader.GetTypeDefinition))
    {
        if ((type.Attributes & TypeAttributes.VisibilityMask) != TypeAttributes.Public
            || !names.TryGetValue(reader.GetString(type.Namespace), out SortedSet<string>? list))
            continue;
        string name = reader.GetString(type.Name).Split('`')[0];
        list.Add(name);
        if (name.EndsWith("Attribute"))
            list.Add(name[..^"Attribute".Length]);
        foreach (MethodDefinition method in type.GetMethods().Select(reader.GetMethodDefinition))
        {
            if ((method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public && IsExtension(reader, method))
                list.Add("." + reader.GetString(method.Name));      // called with a dot in front
        }
    }
}

var output = new StringBuilder("{\n");
output.AppendJoin(",\n", names.Where(n => n.Value.Count > 0).Select(n => $"  \"{n.Key}\": \"{string.Join(' ', n.Value)}\""));
File.WriteAllText(Path.Combine(root, "namespaces.json"), output.Append("\n}\n").ToString());
Console.WriteLine($"namespaces.json: {names.Count(n => n.Value.Count > 0)} namespaces from {libraries.Count} files");
Console.WriteLine($"Not in any library: {string.Join(", ", names.Where(n => n.Value.Count == 0).Select(n => n.Key))}");

static bool IsExtension(MetadataReader reader, MethodDefinition method)
{
    foreach (CustomAttribute attribute in method.GetCustomAttributes().Select(reader.GetCustomAttribute))
    {
        if (attribute.Constructor.Kind == HandleKind.MemberReference
            && reader.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Parent is { Kind: HandleKind.TypeReference } type
            && reader.GetString(reader.GetTypeReference((TypeReferenceHandle)type).Name) == "ExtensionAttribute")
            return true;
        if (attribute.Constructor.Kind == HandleKind.MethodDefinition
            && reader.GetString(reader.GetTypeDefinition(reader.GetMethodDefinition(
                (MethodDefinitionHandle)attribute.Constructor).GetDeclaringType()).Name) == "ExtensionAttribute")
            return true;
    }
    return false;
}
