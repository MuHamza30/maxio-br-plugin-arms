using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// crosssite/copycreditcard
/// </summary>
public record CopyCreditCardRequest
{
    /// <summary>
    /// The siteId of the source clientId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceSiteId")]
    public int? SourceSiteId { get; init; }

    /// <summary>
    /// The clientId at the source siteId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceClientId")]
    public string? SourceClientId { get; init; }

    /// <summary>
    /// The unique clidnetId at the source siteId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceUniqueClientId")]
    public long? SourceUniqueClientId { get; init; }

    /// <summary>
    /// The siteId of the target clientId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetSiteId")]
    public int? TargetSiteId { get; init; }

    /// <summary>
    /// The clientId at the target siteId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetClientId")]
    public string? TargetClientId { get; init; }

    /// <summary>
    /// The unique clidnetId at the target siteId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetUniqueClientId")]
    public long? TargetUniqueClientId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
