using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace MasonLab.OpenApi.Enums.Tests;

/// <summary>Runs a small API in memory and returns the schemas of its OpenAPI document.</summary>
internal static class OpenApiHost
{
    public static async Task<JsonObject> SchemasAsync(
        Action<Microsoft.AspNetCore.OpenApi.OpenApiOptions>? openApi,
        Action<JsonSerializerOptions>? json = null,
        bool nullableItems = false)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.ConfigureHttpJsonOptions(options => json?.Invoke(options.SerializerOptions));
        builder.Services.AddOpenApi(options => openApi?.Invoke(options));
        await using var app = builder.Build();
        app.MapOpenApi();
        if (nullableItems)
        {
            // A list of a nullable enum makes the generator add null to the shared enum schema.
            app.MapGet("/schedule", () => new Schedule([Frequency.Daily, null]));
        }

        app.MapGet("/report", () => new Report(Frequency.Daily, Priority.Normal, ExportFormat.Csv, null));

        await app.StartAsync(TestContext.Current.CancellationToken);
        using var client = app.GetTestClient();
        var text = await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative), TestContext.Current.CancellationToken);
        await app.StopAsync(TestContext.Current.CancellationToken);
        return JsonNode.Parse(text)!["components"]!["schemas"]!.AsObject();
    }

    public static void StringEnums(JsonSerializerOptions options) =>
        options.Converters.Add(new JsonStringEnumConverter());

    public static void CamelCaseEnums(JsonSerializerOptions options) =>
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

    public static string[] Strings(JsonNode? node) =>
        [.. node!.AsArray().Select(item => item is null || item.GetValueKind() == JsonValueKind.Null ? "null" : item.ToJsonString().Trim('"'))];
}
