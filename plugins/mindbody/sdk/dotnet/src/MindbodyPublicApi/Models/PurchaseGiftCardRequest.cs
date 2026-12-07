using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record PurchaseGiftCardRequest
{
    /// <summary>
    /// When <c>true</c>, allows you to test the request without affecting the database.&lt;br /&gt;
    /// When <c>false</c>, the request is carried out and the database is affected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// The ID of the location where the gift card is being sold.
    /// </summary>
    [JsonPropertyName("LocationId")]
    public required int LocationId { get; init; }

    /// <summary>
    /// The ID of the layout used for the gift card’s image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LayoutId")]
    public int? LayoutId { get; init; }

    /// <summary>
    /// The RSSID of the client who is purchasing the gift card.
    /// </summary>
    [JsonPropertyName("PurchaserClientId")]
    public required string PurchaserClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The product ID of the gift card being purchased.
    /// </summary>
    [JsonPropertyName("GiftCardId")]
    public required int GiftCardId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that a purchase receipt email should be sent to the purchasing client, if all settings are correctly configured.&lt;br /&gt;
    /// When <c>false</c>, no email is sent to the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmailReceipt")]
    public bool? SendEmailReceipt { get; init; }

    /// <summary>
    /// The email address to send the gift card image to. This parameter is required if the <c>LayoutId</c> is not 0.&lt;br /&gt;
    /// Maximum length: <b>100</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientEmail")]
    public string? RecipientEmail { get; init; }

    /// <summary>
    /// The name of the person who is to receive the gift card. This parameter is required if the <c>LayoutId</c> is not 0.&lt;br /&gt;
    /// Maximum length: <b>50</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientName")]
    public string? RecipientName { get; init; }

    /// <summary>
    /// The text to use as the title of the gift card, for example: Happy Birthday, Maria! This parameter is required if the <c>LayoutId</c> is not 0.&lt;br /&gt;
    /// Maximum length: <b>50</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Title")]
    public string? Title { get; init; }

    /// <summary>
    /// A personal message to include in the gift card.&lt;br /&gt;
    /// Maximum length: <b>300</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GiftMessage")]
    public string? GiftMessage { get; init; }

    /// <summary>
    /// The date that the gift card’s image is to be delivered to the recipient. This parameter cannot be set to a date in the past. This parameter is required if the <c>LayoutId</c> is not 0.
    /// Default: <b>today</b>
    /// Minimum: <b>today</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryDate")]
    public DateTimeOffset? DeliveryDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentInfo")]
    public CheckoutPaymentInfo? PaymentInfo { get; init; }

    /// <summary>
    /// The ID of the staff member who is to be marked as the sales rep for this gift card purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesRepId")]
    public long? SalesRepId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the consumer is available to address any SCA challenge issued by the bank.  EU Only.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConsumerPresent")]
    public bool? ConsumerPresent { get; init; }

    /// <summary>
    /// This is the Url the consumer will be redirected back to after completion of the Banks SCA challenge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentAuthenticationCallbackUrl")]
    public string? PaymentAuthenticationCallbackUrl { get; init; }

    /// <summary>
    /// Sets the barcode ID of the giftcard. When not provided, a barcode ID is automatically generated.&lt;br /&gt;
    /// If a giftcard with the given barcode ID already exists and the site supports reloadable giftcards, the existing giftcard is reloaded&lt;br /&gt;
    /// Maximum length: <b>100</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BarcodeId")]
    [RegularExpression("^[^<>'\"]{1,100}$")]
    public string? BarcodeId { get; init; }

    /// <summary>
    /// Overrides the name that would otherwise be populated by specifying PurchaserClientId.&lt;br /&gt;
    /// Maximum length: <b>50</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SenderName")]
    [RegularExpression("^[^<>'\"]{1,50}$")]
    public string? SenderName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
