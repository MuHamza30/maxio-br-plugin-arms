using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request for clients/mergeclients
/// </summary>
public record MergeClientsRequest
{
    /// <summary>
    /// The client that will be merged into TargetClientId
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceClientId")]
    public long? SourceClientId { get; init; }

    /// <summary>
    /// The client that will remain
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetClientId")]
    public long? TargetClientId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
