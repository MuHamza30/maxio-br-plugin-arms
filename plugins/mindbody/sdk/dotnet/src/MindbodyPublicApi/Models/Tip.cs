using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Tip
{
    /// <summary>
    /// The ID of the staff member the tip is for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The sale’s ID associated with the tip.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleId")]
    public long? SaleId { get; init; }

    /// <summary>
    /// The date and time when the tip was given.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleDateTime")]
    public DateTimeOffset? SaleDateTime { get; init; }

    /// <summary>
    /// The amount tipped to the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Earnings")]
    public double? Earnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
