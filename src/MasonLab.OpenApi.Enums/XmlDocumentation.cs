using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace MasonLab.OpenApi.Enums;

/// <summary>
/// Member summaries from the XML documentation file the compiler writes beside an assembly
/// (<c>GenerateDocumentationFile</c>). For an assembly loaded from a single-file bundle, the file is looked for in the
/// app's base directory, where <c>dotnet publish</c> leaves it. An assembly without one has none.
/// </summary>
internal static class XmlDocumentation
{
    private static readonly ConcurrentDictionary<Assembly, IReadOnlyDictionary<string, string>> Files = new();

    /// <summary>The summary of enum member <paramref name="name"/>, as plain text; null when it has none.</summary>
    public static string? SummaryOf(Type enumType, string name)
    {
        var summaries = Files.GetOrAdd(enumType.Assembly, Load);
        var id = "F:" + (enumType.FullName ?? enumType.Name).Replace('+', '.') + "." + name;
        return summaries.TryGetValue(id, out var summary) ? summary : null;
    }

    [UnconditionalSuppressMessage(
        "SingleFile",
        "IL3000",
        Justification = "An assembly in a single-file bundle has an empty Location; its file is then looked for by name.")]
    private static IReadOnlyDictionary<string, string> Load(Assembly assembly)
    {
        var path = PathOf(assembly.Location, assembly.GetName().Name, AppContext.BaseDirectory);
        return path is not null && File.Exists(path) ? Parse(path) : new Dictionary<string, string>();
    }

    /// <summary>
    /// Where the documentation file of an assembly is: beside <paramref name="location"/>, or, for a bundled assembly
    /// with no location, <c>{name}.xml</c> in <paramref name="baseDirectory"/>. Null when neither is known.
    /// </summary>
    internal static string? PathOf(string? location, string? name, string? baseDirectory)
    {
        if (!string.IsNullOrEmpty(location))
        {
            return Path.ChangeExtension(location, ".xml");
        }

        return string.IsNullOrEmpty(name) || string.IsNullOrEmpty(baseDirectory) ? null : Path.Combine(baseDirectory, name + ".xml");
    }

    /// <summary>Every <c>F:</c> member's summary in the file at <paramref name="path"/>; unreadable files give none.</summary>
    internal static IReadOnlyDictionary<string, string> Parse(string path)
    {
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var reader = XmlReader.Create(path, settings);
            var document = XDocument.Load(reader);
            var summaries = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var member in document.Descendants("member"))
            {
                var id = (string?)member.Attribute("name");
                var summary = member.Element("summary");
                if (id is null || !id.StartsWith("F:", StringComparison.Ordinal) || summary is null)
                {
                    continue;
                }

                var text = PlainText(summary);
                if (text.Length > 0)
                {
                    summaries[id] = text;
                }
            }

            return summaries;
        }
        catch (Exception exception) when (exception is XmlException or IOException or UnauthorizedAccessException)
        {
            return new Dictionary<string, string>();
        }
    }

    /// <summary>
    /// The element's text with whitespace collapsed; <c>see</c> and <c>paramref</c> become the name they point at.
    /// </summary>
    internal static string PlainText(XElement element)
    {
        var builder = new StringBuilder();
        Append(element, builder);
        return string.Join(' ', builder.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static void Append(XElement element, StringBuilder builder)
    {
        foreach (var node in element.Nodes())
        {
            switch (node)
            {
                case XText text:
                    builder.Append(text.Value);
                    break;
                case XElement { IsEmpty: true } reference:
                    builder.Append(ReferenceName(reference));
                    break;
                case XElement child:
                    Append(child, builder);
                    break;
            }
        }
    }

    private static string ReferenceName(XElement reference)
    {
        var target = (string?)reference.Attribute("cref")
            ?? (string?)reference.Attribute("name")
            ?? (string?)reference.Attribute("langword")
            ?? (string?)reference.Attribute("href")
            ?? string.Empty;
        var colon = target.IndexOf(':', StringComparison.Ordinal);
        if (colon == 1)
        {
            target = target[2..];
        }

        var parenthesis = target.IndexOf('(', StringComparison.Ordinal);
        if (parenthesis >= 0)
        {
            target = target[..parenthesis];
        }

        var dot = target.LastIndexOf('.');
        return dot >= 0 && !target.Contains("://", StringComparison.Ordinal) ? target[(dot + 1)..] : target;
    }
}
