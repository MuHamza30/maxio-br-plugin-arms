using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Validation.Attributes;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Update Product Request Model
/// </summary>
public record UpdateProductRequest
{
    /// <summary>
    /// The unique ID of the product variant, for example, a particular size and color combination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BarcodeId")]
    public string? BarcodeId { get; init; }

    /// <summary>
    /// The price of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    [Minimum(0.0)]
    public double? Price { get; init; }

    /// <summary>
    /// The online price of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlinePrice")]
    [Minimum(0.0)]
    public double? OnlinePrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
