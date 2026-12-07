using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record PurchaseContractRequest
{
    /// <summary>
    /// When <c>true</c>, the Public API validates input information, but does not commit it, so no client data is affected.&lt;br /&gt;
    /// When <c>false</c> or omitted, the transaction is committed, and client data is affected.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// The ID of the location where the client is purchasing the contract; used for AutoPays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The ID of the client. Note that this is not the same as the client’s unique ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The unique ID of the client.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// The ID of the contract being purchased.
    /// </summary>
    [JsonPropertyName("ContractId")]
    public required int ContractId { get; init; }

    /// <summary>
    /// The date that the contract starts.&lt;br /&gt;
    /// Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date on which the first payment is to occur. Possible values:
    /// * Instant
    /// * <c>StartDate</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstPaymentOccurs")]
    public string? FirstPaymentOccurs { get; init; }

    /// <summary>
    /// A representation of the client’s signature. This value can take the form of Base64-encoded byte array. The file type should be PNG. The picture of the client’s signature is uploaded and viewable from the Client Documents page in the Core Business Mode software. The title of the document is:&lt;br /&gt;
    /// clientContractSignature-{uniquePurchasedClientContractID}-{contractName}-{contractStartDate}.{fileType}
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSignature")]
    public string? ClientSignature { get; init; }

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
    /// Information about an individual credit card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreditCardInfo")]
    public CreditCardInfo? CreditCardInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StoredCardInfo")]
    public StoredCardInfo? StoredCardInfo { get; init; }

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
    /// When <c>true</c>, indicates that the direct debit information stored on the client's account is to be used to pay for the contract.&lt;br /&gt;
    /// This is only required if both <c>CreditCardInfo</c> and <c>StoredCardInfo</c> are not passed and <c>UseAccountCredit</c> is false.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseDirectDebit")]
    public bool? UseDirectDebit { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the account credit of the client's account is to be used to pay for the contract.&lt;br /&gt;
    /// This is only required if both <c>CreditCardInfo</c> and <c>StoredCardInfo</c> are not passed and <c>UseDirectDebit</c> is false. &lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseAccountCredit")]
    public bool? UseAccountCredit { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the consumer is present or otherwise able to successfully negotiate an SCA challenge. It is not a good idea to have this always be false as that could very likely lead to a bank declining all transactions for the merchant.
    /// Defaults to <b>false</b>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerPresent")]
    public bool? ConsumerPresent { get; init; }

    /// <summary>
    /// The URL consumer is redirected to if the bank requests SCA. This field is only needed if ConsumerPresent is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentAuthenticationCallbackUrl")]
    public string? PaymentAuthenticationCallbackUrl { get; init; }

    /// <summary>
    /// Optional, date to prorate contract
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProrateDate")]
    public DateTimeOffset? ProrateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseContractRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Test.ValueEquals(other.Test)
            && LocationId.ValueEquals(other.LocationId)
            && ClientId.ValueEquals(other.ClientId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && ContractId.ValueEquals(other.ContractId)
            && StartDate.ValueEquals(other.StartDate)
            && FirstPaymentOccurs.ValueEquals(other.FirstPaymentOccurs)
            && ClientSignature.ValueEquals(other.ClientSignature)
            && PromotionCode.ValueEquals(other.PromotionCode)
            && PromotionCodes.ValueEquals(other.PromotionCodes)
            && CreditCardInfo.ValueEquals(other.CreditCardInfo)
            && StoredCardInfo.ValueEquals(other.StoredCardInfo)
            && SendNotifications.ValueEquals(other.SendNotifications)
            && SalesRepId.ValueEquals(other.SalesRepId)
            && UseDirectDebit.ValueEquals(other.UseDirectDebit)
            && UseAccountCredit.ValueEquals(other.UseAccountCredit)
            && ConsumerPresent.ValueEquals(other.ConsumerPresent)
            && PaymentAuthenticationCallbackUrl.ValueEquals(other.PaymentAuthenticationCallbackUrl)
            && ProrateDate.ValueEquals(other.ProrateDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Test);
        hash.AddValue(LocationId);
        hash.AddValue(ClientId);
        hash.AddValue(UniqueClientId);
        hash.AddValue(ContractId);
        hash.AddValue(StartDate);
        hash.AddValue(FirstPaymentOccurs);
        hash.AddValue(ClientSignature);
        hash.AddValue(PromotionCode);
        hash.AddValue(PromotionCodes);
        hash.AddValue(CreditCardInfo);
        hash.AddValue(StoredCardInfo);
        hash.AddValue(SendNotifications);
        hash.AddValue(SalesRepId);
        hash.AddValue(UseDirectDebit);
        hash.AddValue(UseAccountCredit);
        hash.AddValue(ConsumerPresent);
        hash.AddValue(PaymentAuthenticationCallbackUrl);
        hash.AddValue(ProrateDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
