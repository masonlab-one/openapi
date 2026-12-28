using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace MasonLab.OpenApi.Enums;

/// <summary>
/// Completes every enum schema the ASP.NET Core OpenAPI generator writes: the missing <c>type</c>, the values of an
/// enum sent as a number, and the member names and descriptions as <c>x-enum-varnames</c>,
/// <c>x-enum-descriptions</c> and, on request, <c>x-enumNames</c>. Register it with
/// <see cref="EnumSchemaOpenApiOptionsExtensions.AddEnumSchemas"/>.
/// </summary>
/// <remarks>
/// Values are matched to members by serializing each member with the API's own JSON options, so a naming policy,
/// <c>JsonStringEnumMemberName</c> or a custom converter stays in step. When a value matches no member, the schema
/// keeps its values and gets no names rather than wrong ones.
/// </remarks>
public sealed class EnumSchemaTransformer : IOpenApiSchemaTransformer
{
    /// <summary>The extension openapi-generator, Scalar, Kiota and oapi-codegen read for member names.</summary>
    public const string VarNamesExtension = "x-enum-varnames";

    /// <summary>The extension openapi-generator and Scalar read for member descriptions.</summary>
    public const string DescriptionsExtension = "x-enum-descriptions";

    /// <summary>The extension NSwag and Orval read for member names.</summary>
    public const string NSwagNamesExtension = "x-enumNames";

    private readonly EnumSchemaOptions _options;
    private readonly ConcurrentDictionary<(Type, JsonSerializerOptions), IReadOnlyList<EnumMember>> _members = new();

    /// <summary>Creates the transformer with <paramref name="options"/>, or the defaults when null.</summary>
    public EnumSchemaTransformer(EnumSchemaOptions? options = null) => _options = options ?? new EnumSchemaOptions();

    /// <inheritdoc />
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(context);

        var type = context.JsonTypeInfo.Type;
        var enumType = Nullable.GetUnderlyingType(type) ?? type;
        if (!enumType.IsEnum)
        {
            return Task.CompletedTask;
        }

        var members = _members.GetOrAdd(
            (enumType, context.JsonTypeInfo.Options),
            key => EnumMembers.Read(key.Item1, context.JsonTypeInfo));
        if (members.Count == 0)
        {
            return Task.CompletedTask;
        }

        if (schema.Enum is null or { Count: 0 })
        {
            if (!_options.ListIntegerValues || !IsInteger(schema) || !members.All(member => IsNumber(member.Value)))
            {
                return Task.CompletedTask;
            }

            schema.Enum = [.. Distinct(members).Select(member => member.Value.DeepClone())];
        }

        if (_options.AddMissingType && schema.Type is null && (_options.TypeNullableEnums || !schema.Enum.Any(value => value is null)))
        {
            schema.Type = TypeOf(schema.Enum);
        }

        var named = Match(schema.Enum, members);
        if (named is null)
        {
            return Task.CompletedTask;
        }

        if (_options.AddVarNames)
        {
            SetExtension(schema, VarNamesExtension, named.Select(member => member.Name));
        }

        if (_options.AddNSwagNames)
        {
            SetExtension(schema, NSwagNamesExtension, named.Select(member => member.Name));
        }

        if (_options.AddDescriptions && named.Any(member => member.Description is not null))
        {
            SetExtension(schema, DescriptionsExtension, named.Select(member => member.Description ?? string.Empty));
        }

        if (_options.ListInDescription)
        {
            schema.Description = Describe(schema.Description, named);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// The member for each schema value, in order; null when any non-null value matches no member. A null value
    /// (a nullable enum) is named <c>Null</c> with no description, so the lists stay as long as <c>enum</c>.
    /// </summary>
    internal static IReadOnlyList<EnumMember>? Match(IList<JsonNode> values, IReadOnlyList<EnumMember> members)
    {
        var named = new List<EnumMember>(values.Count);
        foreach (var value in values)
        {
            if (value is null)
            {
                named.Add(new EnumMember("Null", JsonValue.Create("null"), null));
                continue;
            }

            var member = members.FirstOrDefault(candidate => JsonNode.DeepEquals(candidate.Value, value));
            if (member is null)
            {
                return null;
            }

            named.Add(member);
        }

        return named;
    }

    private static IEnumerable<EnumMember> Distinct(IEnumerable<EnumMember> members)
    {
        var seen = new List<JsonNode>();
        foreach (var member in members)
        {
            if (seen.Exists(value => JsonNode.DeepEquals(value, member.Value)))
            {
                continue;
            }

            seen.Add(member.Value);
            yield return member;
        }
    }

    private static bool IsInteger(OpenApiSchema schema) =>
        schema.Type is { } type && (type & JsonSchemaType.Integer) == JsonSchemaType.Integer;

    private static bool IsNumber(JsonNode value) =>
        value.GetValueKind() == JsonValueKind.Number;

    private static JsonSchemaType? TypeOf(IList<JsonNode> values)
    {
        JsonSchemaType? type = null;
        foreach (var value in values)
        {
            var kind = value?.GetValueKind() ?? JsonValueKind.Null;
            JsonSchemaType? next = kind switch
            {
                JsonValueKind.String => JsonSchemaType.String,
                JsonValueKind.Number => JsonSchemaType.Integer,
                JsonValueKind.Null => JsonSchemaType.Null,
                _ => null,
            };
            if (next is null)
            {
                return null;
            }

            type = type is null ? next : type | next;
        }

        // A schema of only nulls is no enum to type.
        return type == JsonSchemaType.Null ? null : type;
    }

    private static void SetExtension(OpenApiSchema schema, string name, IEnumerable<string> values)
    {
        schema.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        schema.Extensions[name] = new JsonNodeExtension(new JsonArray([.. values.Select(value => (JsonNode)JsonValue.Create(value))]));
    }

    private static string Describe(string? description, IReadOnlyList<EnumMember> named)
    {
        var list = new StringBuilder();
        foreach (var member in named)
        {
            if (member.Name == "Null" && member.Description is null)
            {
                continue;
            }

            list.Append("- `").Append(member.Value.ToJsonString().Trim('"')).Append("` ").Append(member.Name);
            if (member.Description is not null)
            {
                list.Append(": ").Append(member.Description);
            }

            list.Append('\n');
        }

        var text = list.ToString().TrimEnd('\n');
        if (string.IsNullOrWhiteSpace(description))
        {
            return text;
        }

        // The same schema object can pass through twice (once per property that uses the enum): list it once.
        var trimmed = description.TrimEnd();
        return trimmed.EndsWith(text, StringComparison.Ordinal) ? trimmed : trimmed + "\n\n" + text;
    }
}
