using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request to initiate a purchase contract.
/// </summary>
public record InitiatePurchaseContractRequest
{
    /// <summary>
    /// When <c>true</c>, the Public API validates input information, but does not commit it, so no client data is affected.&lt;br /&gt;
    /// When <c>false</c> or omitted, the transaction is committed, and client data is affected.&lt;br /&gt;
    /// This endpoint DOES NOT support the <c>Test</c> parameter.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// The ID of the location where the client is purchasing the contract; used for AutoPays. If no location ID is supplied, it defaults to the online store, represented by a null value.
    /// Default: <b>null</b> (Online store location)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The ID of the client. Note that this is not the same as the client’s unique ID.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the contract being purchased.
    /// </summary>
    [JsonPropertyName("ContractId")]
    public required int ContractId { get; init; }

    /// <summary>
    /// A promotion code, if one applies. Promotion codes are applied to items that are both marked as pay now in a contract and are discounted by the promotion code. If a pay now item is an autopay item, its autopay price is the price at the time of checkout, so, if a promotion code was applied, all autopays are scheduled using that discounted price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionCode")]
    public string? PromotionCode { get; init; }

    /// <summary>
    /// Promotion codes, if they apply. Promotion codes are applied to items that are both marked as pay now in a contract and are discounted by the promotion code. If a pay now item is an autopay item, its autopay price is the price at the time of checkout, so, if a promotion code was applied, all autopays are scheduled using that discounted price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionCodes")]
    public IReadOnlyList<string>? PromotionCodes { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that email and SMS notifications should be sent to the client after purchase.&lt;br /&gt;
    /// Default: <b>true</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendNotifications")]
    public bool? SendNotifications { get; init; }

    /// <summary>
    /// The ID of the staff member to be marked as the sales rep for this contract sale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesRepId")]
    public long? SalesRepId { get; init; }

    /// <summary>
    /// The URL consumer is redirected to after the payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentAuthenticationCallbackUrl")]
    public string? PaymentAuthenticationCallbackUrl { get; init; }

    /// <summary>
    /// The type of alternative payment. Possible values are:
    /// * 997 - Indicates that the payment method is iDEAL | Wero.
    /// * 801 - Indicates that the payment method is Apple Pay.
    /// * 996 - Indicates that the payment method is Bancontact.
    /// * 802 - Indicates that the payment method is Google Pay.
    /// </summary>
    [JsonPropertyName("PaymentMethodId")]
    public required int PaymentMethodId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InitiatePurchaseContractRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Test.ValueEquals(other.Test)
            && LocationId.ValueEquals(other.LocationId)
            && ClientId.ValueEquals(other.ClientId)
            && ContractId.ValueEquals(other.ContractId)
            && PromotionCode.ValueEquals(other.PromotionCode)
            && PromotionCodes.ValueEquals(other.PromotionCodes)
            && SendNotifications.ValueEquals(other.SendNotifications)
            && SalesRepId.ValueEquals(other.SalesRepId)
            && PaymentAuthenticationCallbackUrl.ValueEquals(other.PaymentAuthenticationCallbackUrl)
            && PaymentMethodId.ValueEquals(other.PaymentMethodId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Test);
        hash.AddValue(LocationId);
        hash.AddValue(ClientId);
        hash.AddValue(ContractId);
        hash.AddValue(PromotionCode);
        hash.AddValue(PromotionCodes);
        hash.AddValue(SendNotifications);
        hash.AddValue(SalesRepId);
        hash.AddValue(PaymentAuthenticationCallbackUrl);
        hash.AddValue(PaymentMethodId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
