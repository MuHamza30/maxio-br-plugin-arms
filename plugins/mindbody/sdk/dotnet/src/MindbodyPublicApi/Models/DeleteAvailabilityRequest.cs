using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// This is the delete availability request coming DTO
/// </summary>
public record DeleteAvailabilityRequest
{
    /// <summary>
    /// The ID of the availability or unavailability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityId")]
    public int? AvailabilityId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is a test request and no data is deleted from the subscriber’s database.
    /// When <c>false</c>, the record will be deleted.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
