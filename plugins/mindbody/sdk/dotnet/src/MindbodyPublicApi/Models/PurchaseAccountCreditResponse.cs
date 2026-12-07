using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record PurchaseAccountCreditResponse
{
    /// <summary>
    /// The amount paid for the gift card by the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmountPaid")]
    public double? AmountPaid { get; init; }

    /// <summary>
    /// The consumer transaction fee that applies to the purchase. Only returned when a fee applies. This fee is already included in AmountPaid; do not add it again when displaying totals to the end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionFee")]
    public double? TransactionFee { get; init; }

    /// <summary>
    /// The client ID of the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The sale ID of the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleId")]
    public long? SaleId { get; init; }

    /// <summary>
    /// Whether or not an email receipt was sent to the purchaser. If true, a receipt was sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailReceipt")]
    public bool? EmailReceipt { get; init; }

    /// <summary>
    /// Any cart processing failures, for example when SCA challenged, the cart is in PaymentAuthenticationRequired state and at least one of the failures listed will provide an authentication Url.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentProcessingFailures")]
    public IReadOnlyList<PaymentProcessingFailure>? PaymentProcessingFailures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseAccountCreditResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AmountPaid.ValueEquals(other.AmountPaid)
            && TransactionFee.ValueEquals(other.TransactionFee)
            && ClientId.ValueEquals(other.ClientId)
            && SaleId.ValueEquals(other.SaleId)
            && EmailReceipt.ValueEquals(other.EmailReceipt)
            && PaymentProcessingFailures.ValueEquals(other.PaymentProcessingFailures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AmountPaid);
        hash.AddValue(TransactionFee);
        hash.AddValue(ClientId);
        hash.AddValue(SaleId);
        hash.AddValue(EmailReceipt);
        hash.AddValue(PaymentProcessingFailures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
