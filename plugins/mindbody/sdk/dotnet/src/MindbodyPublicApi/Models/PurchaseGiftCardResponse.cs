using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record PurchaseGiftCardResponse
{
    /// <summary>
    /// The barcode ID assigned to the purchased gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BarcodeId")]
    public string? BarcodeId { get; init; }

    /// <summary>
    /// The monetary value of the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public double? Value { get; init; }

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
    /// The name of the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromName")]
    public string? FromName { get; init; }

    /// <summary>
    /// The ID of the layout used for this gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LayoutId")]
    public int? LayoutId { get; init; }

    /// <summary>
    /// Whether or not an email receipt was sent to the purchaser. If true, a receipt was sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailReceipt")]
    public bool? EmailReceipt { get; init; }

    /// <summary>
    /// The client ID of the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PurchaserClientId")]
    public string? PurchaserClientId { get; init; }

    /// <summary>
    /// The purchaser’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PurchaserEmail")]
    public string? PurchaserEmail { get; init; }

    /// <summary>
    /// The recipient’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientEmail")]
    public string? RecipientEmail { get; init; }

    /// <summary>
    /// The sale ID of the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleId")]
    public long? SaleId { get; init; }

    /// <summary>
    /// Any cart processing failures, for example when SCA challenged, the cart is in PaymentAuthenticationRequired state and at least one of the failures listed will provide an authentication Url.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentProcessingFailures")]
    public IReadOnlyList<PaymentProcessingFailure>? PaymentProcessingFailures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseGiftCardResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BarcodeId.ValueEquals(other.BarcodeId)
            && Value.ValueEquals(other.Value)
            && AmountPaid.ValueEquals(other.AmountPaid)
            && TransactionFee.ValueEquals(other.TransactionFee)
            && FromName.ValueEquals(other.FromName)
            && LayoutId.ValueEquals(other.LayoutId)
            && EmailReceipt.ValueEquals(other.EmailReceipt)
            && PurchaserClientId.ValueEquals(other.PurchaserClientId)
            && PurchaserEmail.ValueEquals(other.PurchaserEmail)
            && RecipientEmail.ValueEquals(other.RecipientEmail)
            && SaleId.ValueEquals(other.SaleId)
            && PaymentProcessingFailures.ValueEquals(other.PaymentProcessingFailures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BarcodeId);
        hash.AddValue(Value);
        hash.AddValue(AmountPaid);
        hash.AddValue(TransactionFee);
        hash.AddValue(FromName);
        hash.AddValue(LayoutId);
        hash.AddValue(EmailReceipt);
        hash.AddValue(PurchaserClientId);
        hash.AddValue(PurchaserEmail);
        hash.AddValue(RecipientEmail);
        hash.AddValue(SaleId);
        hash.AddValue(PaymentProcessingFailures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
