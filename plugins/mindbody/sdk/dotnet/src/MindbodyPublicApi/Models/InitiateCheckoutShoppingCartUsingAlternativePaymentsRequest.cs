using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// The API Request model for Initiate Checkout Shopping Cart API.
/// </summary>
public record InitiateCheckoutShoppingCartUsingAlternativePaymentsRequest
{
    /// <summary>
    /// The unique ID of the shopping cart to be processed. You can use this value to maintain a persistent cart. If you do not specify a cart ID, the MINDBODY software generates one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CartId")]
    public string? CartId { get; init; }

    /// <summary>
    /// The RSSID of the client making the purchase. A cart can be validated without a client ID, but a client ID must be specified to complete a sale.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The RSSID of the client paying for the purchase. This client needs to have a relationship of type "Pays for" with the client specified in the "ClientId" field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerClientId")]
    public string? PayerClientId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the contents of the cart are validated, but the transaction does not take place. You should use this parameter during testing and when checking the calculated totals of the items in the cart.&lt;br /&gt;
    /// When <c>false</c>, the transaction takes place and the database is affected.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// A list of the items in the cart.
    /// </summary>
    [JsonPropertyName("Items")]
    public required IReadOnlyList<CheckoutItemWrapper> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When <c>true</c>, indicates that the cart is to be completed by a staff member and is to take place at one of the business’ physical locations.&lt;br /&gt;
    /// When <c>false</c>, indicates that the cart is to be completed by a client from the business’ online store.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InStore")]
    public bool? InStore { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the tax should be calculated.
    /// When <c>false</c>, indicates that the tax should not be calculated.
    /// Default: <b>true</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalculateTax")]
    public bool? CalculateTax { get; init; }

    /// <summary>
    /// Promotion code to be applied to the cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionCode")]
    public string? PromotionCode { get; init; }

    /// <summary>
    /// A list of payment information objects to be applied to payment against the items in the cart.
    /// </summary>
    [JsonPropertyName("Payments")]
    public required IReadOnlyList<CheckoutAlternativePaymentInfo> Payments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When <c>true</c>, sends a purchase receipt email to the client. Note that all appropriate permissions and settings must be enabled for the client to receive an email.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    /// <summary>
    /// The location ID to be used for pulling business mode prices and taxes. If no location ID is supplied, it defaults to the online store, represented by a null value.
    /// Default: <b>null</b> (the online store)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The URL consumer is redirected to after the payment.
    /// </summary>
    [JsonPropertyName("PaymentAuthenticationCallbackUrl")]
    public required string PaymentAuthenticationCallbackUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of TransactionIds provided with initial response containing SCA Challenge URLs for ConsumerPresent transactions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionIds")]
    public IReadOnlyList<int>? TransactionIds { get; init; }

    /// <summary>
    /// the flag to check billing post code is required or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsBillingPostalCodeRequired")]
    public bool? IsBillingPostalCodeRequired { get; init; }

    /// <summary>
    /// When <c>true</c>, enforces "sell at" location restrictions on the cart items.
    /// When <c>false</c>, "sell at" location restrictions are not enforced.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnforceLocationRestrictions")]
    public bool? EnforceLocationRestrictions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InitiateCheckoutShoppingCartUsingAlternativePaymentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CartId.ValueEquals(other.CartId)
            && ClientId.ValueEquals(other.ClientId)
            && PayerClientId.ValueEquals(other.PayerClientId)
            && Test.ValueEquals(other.Test)
            && Items.ValueEquals(other.Items)
            && InStore.ValueEquals(other.InStore)
            && CalculateTax.ValueEquals(other.CalculateTax)
            && PromotionCode.ValueEquals(other.PromotionCode)
            && Payments.ValueEquals(other.Payments)
            && SendEmail.ValueEquals(other.SendEmail)
            && LocationId.ValueEquals(other.LocationId)
            && PaymentAuthenticationCallbackUrl.ValueEquals(other.PaymentAuthenticationCallbackUrl)
            && TransactionIds.ValueEquals(other.TransactionIds)
            && IsBillingPostalCodeRequired.ValueEquals(other.IsBillingPostalCodeRequired)
            && EnforceLocationRestrictions.ValueEquals(other.EnforceLocationRestrictions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CartId);
        hash.AddValue(ClientId);
        hash.AddValue(PayerClientId);
        hash.AddValue(Test);
        hash.AddValue(Items);
        hash.AddValue(InStore);
        hash.AddValue(CalculateTax);
        hash.AddValue(PromotionCode);
        hash.AddValue(Payments);
        hash.AddValue(SendEmail);
        hash.AddValue(LocationId);
        hash.AddValue(PaymentAuthenticationCallbackUrl);
        hash.AddValue(TransactionIds);
        hash.AddValue(IsBillingPostalCodeRequired);
        hash.AddValue(EnforceLocationRestrictions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
