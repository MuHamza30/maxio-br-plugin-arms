using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the pagination used.
/// </summary>
public record PaginationModel
{
    /// <summary>
    /// Page number of results in dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageNumber")]
    public int? PageNumber { get; init; }

    /// <summary>
    /// Number of results returned in this response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageSize")]
    public int? PageSize { get; init; }

    /// <summary>
    /// Total number of results in dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalResultCount")]
    public int? TotalResultCount { get; init; }

    /// <summary>
    /// Total number of page in dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalPageCount")]
    public int? TotalPageCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
