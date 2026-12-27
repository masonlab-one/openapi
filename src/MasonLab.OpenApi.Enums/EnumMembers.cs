using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace MasonLab.OpenApi.Enums;

/// <summary>Reads an enum's members, each serialized the way the API itself writes it.</summary>
internal static class EnumMembers
{
    /// <summary>
    /// Every declared member of <paramref name="enumType"/>, in declaration order, valued by serializing it with
    /// <paramref name="typeInfo"/>, so a naming policy or <c>JsonStringEnumMemberName</c> is honoured.
    /// </summary>
    public static IReadOnlyList<EnumMember> Read(Type enumType, JsonTypeInfo typeInfo)
    {
        var members = new List<EnumMember>();
        foreach (var underlying in Enum.GetValuesAsUnderlyingType(enumType))
        {
            var value = Enum.ToObject(enumType, underlying);
            var name = Enum.GetName(enumType, value);
            if (name is null)
            {
                continue;
            }

            var json = JsonSerializer.SerializeToNode(value, typeInfo);
            if (json is null)
            {
                continue;
            }

            members.Add(new EnumMember(name, json, DescriptionOf(enumType, name)));
        }

        return members;
    }

    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2070",
        Justification = "A trimmed field only loses its description; the names and values do not come from reflection.")]
    private static string? DescriptionOf(Type enumType, string name)
    {
        var field = enumType.GetField(name, BindingFlags.Public | BindingFlags.Static);
        if (field is null)
        {
            return null;
        }

        var attribute = field.GetCustomAttribute<DescriptionAttribute>();
        return !string.IsNullOrWhiteSpace(attribute?.Description)
            ? attribute.Description
            : XmlDocumentation.SummaryOf(enumType, name);
    }
}
