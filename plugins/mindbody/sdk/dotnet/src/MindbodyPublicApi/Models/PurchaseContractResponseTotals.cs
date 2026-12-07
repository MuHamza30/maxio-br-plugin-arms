using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Totals for the purchase
/// </summary>
public record PurchaseContractResponseTotals
{
    /// <summary>
    /// Total payment amount
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Total")]
    public double? Total { get; init; }

    /// <summary>
    /// The consumer transaction fee that applies to the purchase. Only returned when a fee applies. This fee is already included in Total; do not add it again when displaying totals to the end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionFee")]
    public double? TransactionFee { get; init; }

    /// <summary>
    /// Sub total. For VAT, sum of asking prices (include taxes, excludes discounts). For non vat, excludes taxes and discounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubTotal")]
    public double? SubTotal { get; init; }

    /// <summary>
    /// Discount
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Discount")]
    public double? Discount { get; init; }

    /// <summary>
    /// Tax
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax")]
    public double? Tax { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
