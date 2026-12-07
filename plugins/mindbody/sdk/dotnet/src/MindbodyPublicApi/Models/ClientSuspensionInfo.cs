using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A Client DTO with Suspension Information
/// </summary>
public record ClientSuspensionInfo
{
    /// <summary>
    /// When 'true', indicates that the client is suspended from booking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookingSuspended")]
    public bool? BookingSuspended { get; init; }

    /// <summary>
    /// Indicates the Date that BookingSuspension starts 'YYYY-MM-DD'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionStartDate")]
    public string? SuspensionStartDate { get; init; }

    /// <summary>
    /// Indicates the Date that BookingSuspension ends 'YYYY-MM-DD'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionEndDate")]
    public string? SuspensionEndDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
