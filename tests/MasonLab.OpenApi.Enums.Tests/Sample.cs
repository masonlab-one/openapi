using System.ComponentModel;
using System.Text.Json.Serialization;

namespace MasonLab.OpenApi.Enums.Tests;

/// <summary>How often a report is sent.</summary>
public enum Frequency
{
    /// <summary>Once a day, at <see cref="System.DateTime"/> midnight.</summary>
    Daily,

    [Description("Every Monday")]
    Weekly,

    Monthly,
}

public enum Priority
{
    Low = 1,

    /// <summary>The default.</summary>
    Normal = 5,

    High = 10,

    Urgent = High,
}

public enum ExportFormat
{
    [JsonStringEnumMemberName("csv")]
    Csv,

    [JsonStringEnumMemberName("xlsx")]
    [Description("Excel workbook")]
    Excel,
}

public sealed record Report(Frequency Frequency, Priority Priority, ExportFormat Format, Frequency? Fallback);

/// <summary>A list that may hold gaps, so its items are a nullable enum.</summary>
public sealed record Schedule(IReadOnlyList<Frequency?> Slots);
