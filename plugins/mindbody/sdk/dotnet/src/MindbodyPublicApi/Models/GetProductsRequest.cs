using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a request to get products with optional filters.
/// </summary>
public record GetProductsRequest
{
    /// <summary>
    /// The barcode number of the product to be filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductIds")]
    public IReadOnlyList<string>? ProductIds { get; init; }

    /// <summary>
    /// A search filter, used for searching by term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchText")]
    public string? SearchText { get; init; }

    /// <summary>
    /// A list of revenue category IDs to filter by. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoryIds")]
    public IReadOnlyList<int>? CategoryIds { get; init; }

    /// <summary>
    /// A list of subcategory IDs to filter by. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubCategoryIds")]
    public IReadOnlyList<int>? SubCategoryIds { get; init; }

    /// <summary>
    /// A list of secondary categories to filter by. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryCategoryIds")]
    public IReadOnlyList<int>? SecondaryCategoryIds { get; init; }

    /// <summary>
    /// When <c>true</c>, only products that can be sold online are returned.&lt;br /&gt;
    /// When <c>false</c>, all products are returned.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SellOnline")]
    public bool? SellOnline { get; init; }

    /// <summary>
    /// The location ID to use to determine the tax for the products that this request returns.&lt;br /&gt;
    /// Default: <b>online store</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetProductsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductIds.ValueEquals(other.ProductIds)
            && SearchText.ValueEquals(other.SearchText)
            && CategoryIds.ValueEquals(other.CategoryIds)
            && SubCategoryIds.ValueEquals(other.SubCategoryIds)
            && SecondaryCategoryIds.ValueEquals(other.SecondaryCategoryIds)
            && SellOnline.ValueEquals(other.SellOnline)
            && LocationId.ValueEquals(other.LocationId)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductIds);
        hash.AddValue(SearchText);
        hash.AddValue(CategoryIds);
        hash.AddValue(SubCategoryIds);
        hash.AddValue(SecondaryCategoryIds);
        hash.AddValue(SellOnline);
        hash.AddValue(LocationId);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
