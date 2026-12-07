using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CheckoutShoppingCartRequest
{
    /// <summary>
    /// The unique ID of the shopping cart to be processed. You can use this value to maintain a persistent cart. If you do not specify a cart ID, the MINDBODY software generates one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CartId")]
    public string? CartId { get; init; }

    /// <summary>
    /// The RSSID of the client making the purchase. A 'ClientId' OR 'UniqueClientId' must be specified to complete a sale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The UniqueId of the client making the purchase. A 'ClientId' OR 'UniqueClientId' must be specified to complete a sale.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// The RSSID of the client paying for the purchase. This client needs to have a relationship of type "Pays for" with the client specified in the 'ClientId' or 'UniqueClientId' fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerClientId")]
    public string? PayerClientId { get; init; }

    /// <summary>
    /// The UniqueId of the client paying for the purchase. This client needs to have a relationship of type "Pays for" with the client specified in the 'ClientId' or 'UniqueClientId' field.
    /// Note: you need to provide the 'UniquePayerClientId' OR the 'PayerClientId'. If both are provided, the 'UniquePayerClientId' takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniquePayerClientId")]
    public long? UniquePayerClientId { get; init; }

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
    public required IReadOnlyList<CheckoutPaymentInfo> Payments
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
    /// The byte array data of the signature image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Image")]
    public string? Image { get; init; }

    /// <summary>
    /// The name of the signature image being uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageFileName")]
    public string? ImageFileName { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the consumer is present or otherwise able to successfully negotiate an SCA challenge. It is not a good idea to have this always be <c>false</c> as that could very likely lead to a bank declining all transactions for the merchant.
    /// Defaults to <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerPresent")]
    public bool? ConsumerPresent { get; init; }

    /// <summary>
    /// The URL consumer is redirected to if the bank requests SCA. This field is only needed if ConsumerPresent is <c>true</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentAuthenticationCallbackUrl")]
    public string? PaymentAuthenticationCallbackUrl { get; init; }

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

    public virtual bool Equals(CheckoutShoppingCartRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CartId.ValueEquals(other.CartId)
            && ClientId.ValueEquals(other.ClientId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && PayerClientId.ValueEquals(other.PayerClientId)
            && UniquePayerClientId.ValueEquals(other.UniquePayerClientId)
            && Test.ValueEquals(other.Test)
            && Items.ValueEquals(other.Items)
            && InStore.ValueEquals(other.InStore)
            && CalculateTax.ValueEquals(other.CalculateTax)
            && PromotionCode.ValueEquals(other.PromotionCode)
            && Payments.ValueEquals(other.Payments)
            && SendEmail.ValueEquals(other.SendEmail)
            && LocationId.ValueEquals(other.LocationId)
            && Image.ValueEquals(other.Image)
            && ImageFileName.ValueEquals(other.ImageFileName)
            && ConsumerPresent.ValueEquals(other.ConsumerPresent)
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
        hash.AddValue(UniqueClientId);
        hash.AddValue(PayerClientId);
        hash.AddValue(UniquePayerClientId);
        hash.AddValue(Test);
        hash.AddValue(Items);
        hash.AddValue(InStore);
        hash.AddValue(CalculateTax);
        hash.AddValue(PromotionCode);
        hash.AddValue(Payments);
        hash.AddValue(SendEmail);
        hash.AddValue(LocationId);
        hash.AddValue(Image);
        hash.AddValue(ImageFileName);
        hash.AddValue(ConsumerPresent);
        hash.AddValue(PaymentAuthenticationCallbackUrl);
        hash.AddValue(TransactionIds);
        hash.AddValue(IsBillingPostalCodeRequired);
        hash.AddValue(EnforceLocationRestrictions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
