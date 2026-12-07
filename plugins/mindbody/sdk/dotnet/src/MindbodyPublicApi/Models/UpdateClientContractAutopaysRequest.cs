using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateClientContractAutopaysRequest
{
    /// <summary>
    /// Client Contract Id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientContractId")]
    public int? ClientContractId { get; init; }

    /// <summary>
    /// Autopay start date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopayStartDate")]
    public DateTimeOffset? AutopayStartDate { get; init; }

    /// <summary>
    /// (optional) - Indefinite if not provided
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopayEndDate")]
    public DateTimeOffset? AutopayEndDate { get; init; }

    /// <summary>
    /// Product Id to update (optional if contract has only one product)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    /// <summary>
    /// (optional) - Replaces the product with this product
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplaceWithProductId")]
    public int? ReplaceWithProductId { get; init; }

    /// <summary>
    /// Overrides autopay amount or amount that would come from ProductId
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amount")]
    public double? Amount { get; init; }

    /// <summary>
    /// (optional) - If true, will update autopays with any productID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverwriteAllProductIDs")]
    public bool? OverwriteAllProductIDs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
