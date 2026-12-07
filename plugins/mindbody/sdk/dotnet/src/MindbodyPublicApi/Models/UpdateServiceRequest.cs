using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Validation.Attributes;

namespace MindbodyPublicApi.Models;

/// <summary>
/// This class represents the request parameters for the update service API
/// </summary>
public record UpdateServiceRequest
{
    /// <summary>
    /// The barcode ID of the pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BarcodeId")]
    public string? BarcodeId { get; init; }

    /// <summary>
    /// The cost of the pricing option when sold at a physical location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    [Minimum(0.0)]
    public double? Price { get; init; }

    /// <summary>
    /// The cost of the pricing option when sold online.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlinePrice")]
    [Minimum(0.0)]
    public double? OnlinePrice { get; init; }

    /// <summary>
    /// When true, propagates the new Price to all preexisting contract templates
    /// that reference this pricing option and recalculates their autopay totals.
    /// Requires the EditPricingOptionPrice staff permission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateContractPrices")]
    public bool? UpdateContractPrices { get; init; }

    /// <summary>
    /// When true (and UpdateContractPrices is also true), updates pending EFT
    /// schedule amounts for this product on or after AutopayUpdateFromDate.
    /// Month-to-month contract schedules are excluded from this update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateAutopayPrices")]
    public bool? UpdateAutopayPrices { get; init; }

    /// <summary>
    /// The earliest schedule date from which EFT amounts should be updated.
    /// Required when UpdateAutopayPrices is true. Must be a present or future date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopayUpdateFromDate")]
    public DateTimeOffset? AutopayUpdateFromDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
