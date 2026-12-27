using System.Text.Json.Nodes;

namespace MasonLab.OpenApi.Enums;

/// <summary>One enum member as the schema sees it: its C# name, its JSON value and its description, if any.</summary>
internal sealed record EnumMember(string Name, JsonNode Value, string? Description);
