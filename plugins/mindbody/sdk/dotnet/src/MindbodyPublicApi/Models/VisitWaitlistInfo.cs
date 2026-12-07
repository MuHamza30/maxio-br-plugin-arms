using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A Visit DTO with Waitlist Information
/// </summary>
public record VisitWaitlistInfo
{
    /// <summary>
    /// waitlist entry Id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistId")]
    public int? WaitlistId { get; init; }

    /// <summary>
    /// order of the waitlist entry
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistOrderNumber")]
    public int? WaitlistOrderNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
