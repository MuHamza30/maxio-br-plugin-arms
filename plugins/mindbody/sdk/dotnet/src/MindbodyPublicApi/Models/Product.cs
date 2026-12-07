using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a product.
/// </summary>
public record Product
{
    /// <summary>
    /// The unique ID associated with product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    /// <summary>
    /// The barcode number of the product. This is the <c>PurchasedItems[].BarcodeId</c> returned from GET Sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The revenue category ID of the product. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoryId")]
    public int? CategoryId { get; init; }

    /// <summary>
    /// The SubCategory ID of the product. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubCategoryId")]
    public int? SubCategoryId { get; init; }

    /// <summary>
    /// The SecondaryCategory ID of the product. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryCategoryId")]
    public int? SecondaryCategoryId { get; init; }

    /// <summary>
    /// The price of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    public double? Price { get; init; }

    /// <summary>
    /// If tax inclusive-pricing is enabled, this field shows how much tax was added to the price. To fetch this value <c>LocationId</c> must be passed as a query parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxIncluded")]
    public double? TaxIncluded { get; init; }

    /// <summary>
    /// The tax rate that was applied to this purchase. To fetch this value <c>LocationId</c> must be passed as a query parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxRate")]
    public double? TaxRate { get; init; }

    /// <summary>
    /// The unique ID of the product group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public int? GroupId { get; init; }

    /// <summary>
    /// The name of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The online price of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlinePrice")]
    public double? OnlinePrice { get; init; }

    /// <summary>
    /// A short text description of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortDescription")]
    public string? ShortDescription { get; init; }

    /// <summary>
    /// A long, more detailed text description of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LongDescription")]
    public string? LongDescription { get; init; }

    /// <summary>
    /// The Type group of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeGroup")]
    public int? TypeGroup { get; init; }

    /// <summary>
    /// The unique ID of the supplier of product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupplierId")]
    public int? SupplierId { get; init; }

    /// <summary>
    /// The Supplier Name of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupplierName")]
    public string? SupplierName { get; init; }

    /// <summary>
    /// The URL of the image associated with this product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageURL")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// A color used by products.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Color")]
    public Color? Color { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Size")]
    public Size? Size { get; init; }

    /// <summary>
    /// The ID number attributed to the product by the manufacturer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManufacturerId")]
    public string? ManufacturerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
