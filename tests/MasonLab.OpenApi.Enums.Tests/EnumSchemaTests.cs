using System.Text.Json.Nodes;

namespace MasonLab.OpenApi.Enums.Tests;

public sealed class EnumSchemaTests
{
    [Fact]
    public async Task Without_the_package_a_string_enum_has_no_type()
    {
        var schemas = await OpenApiHost.SchemasAsync(null, OpenApiHost.StringEnums);

        var frequency = schemas["Frequency"]!;
        Assert.Equal(["Daily", "Weekly", "Monthly"], OpenApiHost.Strings(frequency["enum"]));
        Assert.Null(frequency["type"]);
        Assert.Null(frequency["x-enum-varnames"]);
    }

    [Fact]
    public async Task A_string_enum_gets_its_type_names_and_descriptions()
    {
        var schemas = await OpenApiHost.SchemasAsync(options => options.AddEnumSchemas(), OpenApiHost.StringEnums);

        var frequency = schemas["Frequency"]!;
        Assert.Equal("string", frequency["type"]!.GetValue<string>());
        Assert.Equal(["Daily", "Weekly", "Monthly"], OpenApiHost.Strings(frequency["x-enum-varnames"]));
        Assert.Equal(
            ["Once a day, at DateTime midnight.", "Every Monday", ""],
            OpenApiHost.Strings(frequency["x-enum-descriptions"]));
        Assert.Null(frequency["x-enumNames"]);
    }

    [Fact]
    public async Task A_naming_policy_changes_the_values_but_not_the_names()
    {
        var schemas = await OpenApiHost.SchemasAsync(options => options.AddEnumSchemas(), OpenApiHost.CamelCaseEnums);

        var frequency = schemas["Frequency"]!;
        Assert.Equal(["daily", "weekly", "monthly"], OpenApiHost.Strings(frequency["enum"]));
        Assert.Equal(["Daily", "Weekly", "Monthly"], OpenApiHost.Strings(frequency["x-enum-varnames"]));
    }

    [Fact]
    public async Task A_renamed_member_is_matched_by_its_json_name()
    {
        var schemas = await OpenApiHost.SchemasAsync(options => options.AddEnumSchemas(), OpenApiHost.StringEnums);

        var format = schemas["ExportFormat"]!;
        Assert.Equal(["csv", "xlsx"], OpenApiHost.Strings(format["enum"]));
        Assert.Equal(["Csv", "Excel"], OpenApiHost.Strings(format["x-enum-varnames"]));
        Assert.Equal(["", "Excel workbook"], OpenApiHost.Strings(format["x-enum-descriptions"]));
    }

    [Fact]
    public async Task A_numeric_enum_gets_its_values_listed_once_each()
    {
        var schemas = await OpenApiHost.SchemasAsync(options => options.AddEnumSchemas());

        var priority = schemas["Priority"]!;
        Assert.Equal("integer", priority["type"]!.GetValue<string>());
        Assert.Equal(["1", "5", "10"], OpenApiHost.Strings(priority["enum"]));
        Assert.Equal(["Low", "Normal", "High"], OpenApiHost.Strings(priority["x-enum-varnames"]));
        Assert.Equal(["", "The default.", ""], OpenApiHost.Strings(priority["x-enum-descriptions"]));
    }

    [Fact]
    public async Task Integer_values_stay_unlisted_when_turned_off()
    {
        var schemas = await OpenApiHost.SchemasAsync(options => options.AddEnumSchemas(enums => enums.ListIntegerValues = false));

        var priority = schemas["Priority"]!;
        Assert.Null(priority["enum"]);
        Assert.Null(priority["x-enum-varnames"]);
    }

    [Fact]
    public async Task Each_part_can_be_turned_off()
    {
        var schemas = await OpenApiHost.SchemasAsync(
            options => options.AddEnumSchemas(enums =>
            {
                enums.AddMissingType = false;
                enums.AddVarNames = false;
                enums.AddDescriptions = false;
            }),
            OpenApiHost.StringEnums);

        var frequency = schemas["Frequency"]!;
        Assert.Null(frequency["type"]);
        Assert.Null(frequency["x-enum-varnames"]);
        Assert.Null(frequency["x-enum-descriptions"]);
    }

    [Fact]
    public async Task NSwag_names_and_a_description_list_are_added_on_request()
    {
        var schemas = await OpenApiHost.SchemasAsync(
            options => options.AddEnumSchemas(enums =>
            {
                enums.AddNSwagNames = true;
                enums.ListInDescription = true;
            }),
            OpenApiHost.StringEnums);

        var frequency = schemas["Frequency"]!;
        Assert.Equal(["Daily", "Weekly", "Monthly"], OpenApiHost.Strings(frequency["x-enumNames"]));
        Assert.Equal(
            "How often a report is sent.\n\n- `Daily` Daily: Once a day, at DateTime midnight.\n- `Weekly` Weekly: Every Monday\n- `Monthly` Monthly",
            frequency["description"]!.GetValue<string>());
    }

    [Fact]
    public async Task A_nullable_enum_property_still_points_at_one_completed_schema()
    {
        var schemas = await OpenApiHost.SchemasAsync(options => options.AddEnumSchemas(), OpenApiHost.StringEnums);

        var report = schemas["Report"]!["properties"]!;
        Assert.Contains("Frequency", report["fallback"]!.ToJsonString(), StringComparison.Ordinal);
        Assert.Equal(["Daily", "Weekly", "Monthly"], OpenApiHost.Strings(schemas["Frequency"]!["x-enum-varnames"]));
    }

    [Fact]
    public void An_unknown_value_names_nothing()
    {
        var members = new[] { new EnumMember("Daily", JsonValue.Create("Daily"), null) };

        Assert.Null(EnumSchemaTransformer.Match([JsonValue.Create("Weekly")], members));
        Assert.Single(EnumSchemaTransformer.Match([JsonValue.Create("Daily")], members)!);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_list_of_a_nullable_enum_types_the_shared_schema_only_when_asked(bool typeNullable)
    {
        var schemas = await OpenApiHost.SchemasAsync(
            options => options.AddEnumSchemas(enums => enums.TypeNullableEnums = typeNullable),
            OpenApiHost.StringEnums,
            nullableItems: true);

        var frequency = schemas["Frequency"]!;
        Assert.Equal(["Daily", "Weekly", "Monthly", "null"], OpenApiHost.Strings(frequency["enum"]));
        Assert.Equal(typeNullable ? ["null", "string"] : null, frequency["type"] is { } type ? OpenApiHost.Strings(type) : null);
        Assert.Equal(["Daily", "Weekly", "Monthly", "Null"], OpenApiHost.Strings(frequency["x-enum-varnames"]));
        Assert.Equal("string", schemas["Priority"]!["type"]!.GetValue<string>());
    }
}
