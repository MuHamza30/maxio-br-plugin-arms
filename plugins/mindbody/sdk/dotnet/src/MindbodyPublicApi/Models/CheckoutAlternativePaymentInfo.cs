using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request object to capture Alternative Payment information.
/// </summary>
public record CheckoutAlternativePaymentInfo
{
    /// <summary>
    /// The type of alternative payment. Possible values are:
    /// * 997 - Indicates that this payment item is iDEAL | Wero.
    /// * 801 - Indicates that this payment item is Apple Pay.
    /// * 996 - Indicates that this payment item is Bancontact.
    /// * 802 - Indicates that this payment item is Google Pay.
    /// </summary>
    [JsonPropertyName("PaymentMethodId")]
    public required int PaymentMethodId { get; init; }

    /// <summary>
    /// The amount to be paid
    /// </summary>
    [JsonPropertyName("Amount")]
    public required double Amount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
