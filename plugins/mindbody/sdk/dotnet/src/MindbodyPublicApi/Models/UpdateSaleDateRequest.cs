using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Update Sales Date Request Model
/// </summary>
public record UpdateSaleDateRequest
{
    /// <summary>
    /// The Sale ID for which saleDate needs to be updated. This is the <c>Sale[].Id</c> returned from GET Sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleID")]
    public long? SaleId { get; init; }

    /// <summary>
    /// The sale date which needs to be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleDate")]
    public DateTimeOffset? SaleDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
