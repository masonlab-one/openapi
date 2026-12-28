namespace MasonLab.OpenApi.Enums;

/// <summary>
/// What <see cref="EnumSchemaTransformer"/> adds to each enum schema. Every switch but <see cref="AddNSwagNames"/> and
/// <see cref="ListInDescription"/> is on by default.
/// </summary>
public sealed class EnumSchemaOptions
{
    /// <summary>
    /// States <c>type: string</c> (or <c>integer</c>) on an enum schema that has none. Under OpenAPI 3.1 the generator
    /// leaves it off for string enums, and a client generator reading a typeless enum may emit <c>any</c>.
    /// </summary>
    public bool AddMissingType { get; set; } = true;

    /// <summary>
    /// With <see cref="AddMissingType"/>, also types an enum schema whose values include <c>null</c>, as
    /// <c>[string, null]</c> or <c>[integer, null]</c>. The generator can put <c>null</c> into the shared enum schema, such
    /// as when a property is a list of the nullable enum, and a generated client then types the enum itself as nullable
    /// everywhere. Turn it off to leave such schemas untyped, as the generator writes them.
    /// </summary>
    public bool TypeNullableEnums { get; set; } = true;

    /// <summary>
    /// Lists the values of an enum sent as a number, which the generator describes only as an integer, so the other
    /// extensions have values to name.
    /// </summary>
    public bool ListIntegerValues { get; set; } = true;

    /// <summary>
    /// Adds <c>x-enum-varnames</c>: the C# member name of each value, in the order of <c>enum</c>. Read by
    /// openapi-generator, Scalar, Kiota and oapi-codegen.
    /// </summary>
    public bool AddVarNames { get; set; } = true;

    /// <summary>
    /// Adds <c>x-enum-descriptions</c>: each member's <see cref="System.ComponentModel.DescriptionAttribute"/>, else
    /// the summary of its XML comment, else an empty string. Left off when no member has a description.
    /// </summary>
    public bool AddDescriptions { get; set; } = true;

    /// <summary>Adds <c>x-enumNames</c>, the same names in the form NSwag and Orval read.</summary>
    public bool AddNSwagNames { get; set; }

    /// <summary>
    /// Appends a Markdown list of the values with their names and descriptions to the schema's own description, for
    /// a viewer that shows no extension.
    /// </summary>
    public bool ListInDescription { get; set; }
}
