using Microsoft.AspNetCore.OpenApi;

namespace MasonLab.OpenApi.Enums;

/// <summary>Registers <see cref="EnumSchemaTransformer"/> on an OpenAPI document.</summary>
public static class EnumSchemaOpenApiOptionsExtensions
{
    /// <summary>
    /// Completes every enum schema in this document: <c>builder.Services.AddOpenApi(options =>
    /// options.AddEnumSchemas())</c>. <paramref name="configure"/> turns the parts on or off.
    /// </summary>
    public static OpenApiOptions AddEnumSchemas(this OpenApiOptions options, Action<EnumSchemaOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        var settings = new EnumSchemaOptions();
        configure?.Invoke(settings);
        return options.AddSchemaTransformer(new EnumSchemaTransformer(settings));
    }
}
