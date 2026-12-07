using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record PurchaseAccountCreditRequest
{
    /// <summary>
    /// When <c>true</c>, allows you to test the request without affecting the database.
    /// When <c>false</c>, the request is carried out and the database is affected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// The ID of the location where the account credit is being sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The ID of the location where the account credit is being sold.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When <c>true</c>, indicates that a purchase receipt email should be sent to the purchasing client, if all settings are correctly configured.&lt;br /&gt;
    /// When <c>false</c>, no email is sent to the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmailReceipt")]
    public bool? SendEmailReceipt { get; init; }

    /// <summary>
    /// The ID of the staff member to be marked as the sales rep for this account credit sale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesRepId")]
    public long? SalesRepId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the consumer is present or otherwise able to successfully negotiate an SCA challenge.
    ///  It is not a good idea to have this always be false as that could very likely lead to a bank declining all transactions for the merchant. Defaults to false.
    /// Default: <b>false</b>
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentInfo")]
    public CheckoutPaymentInfo? PaymentInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
