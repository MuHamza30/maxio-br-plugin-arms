using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CheckoutPaymentInfo
{
    /// <summary>
    /// The type of payment. Possible values are:
    /// * CreditCard - Indicates that this payment item is a credit card.
    /// * StoredCard - Indicates that this payment item is a credit card stored on the client’s account.
    /// * DirectDebit - Indicates that this payment item is a direct debit.
    /// * EncryptedTrackData - Indicates that this payment item is a swiped credit card.
    /// * TrackData - Indicates that this payment item is a swiped credit card.
    /// * DebitAccount - Indicates that funds should be debited from the client’s account.
    /// * Custom - Indicates that this payment item is a custom payment method configured by the business.
    /// * Comp - Indicates that this payment item is making all or part of the cart’s total complementary.
    /// * Cash - Indicates that this payment item is cash.
    /// * Check - Indicates that this payment item is a check.
    /// * GiftCard - Indicates that this payment item is a gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// Contains information about the cart’s payments. Possible values vary according to the Type property, as below:
    /// * CreditCard Keys - amount, creditCardNumber, expMonth, expYear, cvv, billingName, billingAddress, billingCity, billingState, billingPostalCode, saveInfo, cardId
    /// * StoredCard Keys - amount, lastFour
    /// * DirectDebit Keys - amount
    /// * EncryptedTrackData Keys - amount, trackData
    /// * TrackData Keys - amount, trackData
    /// * DebitAccount Keys - amount
    /// * Custom Keys - amount, id
    /// * Comp Keys - amount
    /// * Cash Keys - amount, notes
    /// * Check Keys - amount, notes
    /// * GiftCard - amount, notes, cardNumber
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CheckoutPaymentInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
