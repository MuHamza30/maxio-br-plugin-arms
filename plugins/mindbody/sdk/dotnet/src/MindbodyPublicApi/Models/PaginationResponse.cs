using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the pagination to use.
/// </summary>
public record PaginationResponse
{
    /// <summary>
    /// Limit from pagination request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedLimit")]
    public int? RequestedLimit { get; init; }

    /// <summary>
    /// Offset from pagination request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedOffset")]
    public int? RequestedOffset { get; init; }

    /// <summary>
    /// Number of results returned in this response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageSize")]
    public int? PageSize { get; init; }

    /// <summary>
    /// Total number of results in dataset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalResults")]
    public int? TotalResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
