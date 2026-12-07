using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record PurchasedItem
{
    /// <summary>
    /// The ID which gets assigned to the item when item is added to the cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleDetailId")]
    public int? SaleDetailId { get; init; }

    /// <summary>
    /// The ID of the purchased item. Use this ID when calling the GET Services or GET Products endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the purchased item was a pricing option for a service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsService")]
    public bool? IsService { get; init; }

    /// <summary>
    /// The barcode number of the purchased item. Use this ID when calling the GET Products endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BarcodeId")]
    public string? BarcodeId { get; init; }

    /// <summary>
    /// The description of the sale transaction/pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The contract purchased by the client. Use this ID when calling the GET Contract endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractId")]
    public int? ContractId { get; init; }

    /// <summary>
    /// The revenue category ID used for sale. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoryId")]
    public int? CategoryId { get; init; }

    /// <summary>
    /// The ID of revenue subcategory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubCategoryId")]
    public int? SubCategoryId { get; init; }

    /// <summary>
    /// er Unit Price of the item purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnitPrice")]
    public double? UnitPrice { get; init; }

    /// <summary>
    /// Quantity of the purchased item, applicable for products only. Note: Negative numbers indicate returned items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quantity")]
    public int? Quantity { get; init; }

    /// <summary>
    /// The percent discount that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscountPercent")]
    public double? DiscountPercent { get; init; }

    /// <summary>
    /// The total discount amount that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscountAmount")]
    public double? DiscountAmount { get; init; }

    /// <summary>
    /// A decimal representation of the first tax rate that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax1")]
    public double? Tax1 { get; init; }

    /// <summary>
    /// A decimal representation of the second tax rate that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax2")]
    public double? Tax2 { get; init; }

    /// <summary>
    /// A decimal representation of the third tax rate that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax3")]
    public double? Tax3 { get; init; }

    /// <summary>
    /// A decimal representation of the fourth tax rate that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax4")]
    public double? Tax4 { get; init; }

    /// <summary>
    /// A decimal representation of the fifth tax rate that was applied to the items subtotal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax5")]
    public double? Tax5 { get; init; }

    /// <summary>
    /// Total tax amount that is summation of tax1, tax2, tax3, tax4 and tax5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxAmount")]
    public double? TaxAmount { get; init; }

    /// <summary>
    /// The items total, once discounts and/or tax was applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAmount")]
    public double? TotalAmount { get; init; }

    /// <summary>
    /// Note made by the customer while purchasing item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the purchased item is returned, <c>false</c> otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Returned")]
    public bool? Returned { get; init; }

    /// <summary>
    /// The payment reference ID generated during payment of sold item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentRefId")]
    public int? PaymentRefId { get; init; }

    /// <summary>
    /// The expiration date of the pricing option purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpDate")]
    public DateTimeOffset? ExpDate { get; init; }

    /// <summary>
    /// The activation date of pricing option purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveDate")]
    public DateTimeOffset? ActiveDate { get; init; }

    /// <summary>
    /// Gift Card BarcodeId
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GiftCardBarcodeId")]
    public string? GiftCardBarcodeId { get; init; }

    /// <summary>
    /// The ClientId of the recipient for this purchased item.
    /// This value may differ from the Sale’s ClientId when items are purchased for another client (e.g., gifting).
    /// Used to attribute the entitlement/ownership of the item to a client other than the purchaser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientClientId")]
    public long? RecipientClientId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
