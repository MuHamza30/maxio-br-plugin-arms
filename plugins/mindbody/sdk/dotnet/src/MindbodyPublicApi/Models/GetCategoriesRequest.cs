using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Get Categories Request Model
/// </summary>
public record GetCategoriesRequest
{
    /// <summary>
    /// When included, the response only contains details about the specified category Ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoryIds")]
    public IReadOnlyList<int>? CategoryIds { get; init; }

    /// <summary>
    /// When included, the response only contains details about the specified subcategory Ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubCategoryIds")]
    public IReadOnlyList<int>? SubCategoryIds { get; init; }

    /// <summary>
    /// When <c>true</c>, the response only contains details about Revenue Categories.
    /// When <c>false</c>, only Product Revenue Categories are returned.
    /// Default: <b>All Categories</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Service")]
    public bool? Service { get; init; }

    /// <summary>
    /// When <c>true</c>, the response only contains categories which are activated.
    /// When <c>false</c>, only deactivated categories are returned.
    /// Default: <b>All Categories</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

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

    public virtual bool Equals(GetCategoriesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CategoryIds.ValueEquals(other.CategoryIds)
            && SubCategoryIds.ValueEquals(other.SubCategoryIds)
            && Service.ValueEquals(other.Service)
            && Active.ValueEquals(other.Active)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CategoryIds);
        hash.AddValue(SubCategoryIds);
        hash.AddValue(Service);
        hash.AddValue(Active);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
