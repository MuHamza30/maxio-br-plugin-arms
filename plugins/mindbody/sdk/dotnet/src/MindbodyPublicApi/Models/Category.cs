using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Category
{
    /// <summary>
    /// The category Id used for api calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// Category Name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoryName")]
    public string? CategoryName { get; init; }

    /// <summary>
    /// Category Description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Category service
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Service")]
    public bool? Service { get; init; }

    /// <summary>
    /// Check if Category is active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// Check if Category is of primary type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsPrimary")]
    public bool? IsPrimary { get; init; }

    /// <summary>
    /// Check if Category is of secondary type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsSecondary")]
    public bool? IsSecondary { get; init; }

    /// <summary>
    /// Category Created DateTime UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDateTimeUTC")]
    public DateTimeOffset? CreatedDateTimeUtc { get; init; }

    /// <summary>
    /// Category Modified DateTime UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifiedDateTimeUTC")]
    public DateTimeOffset? ModifiedDateTimeUtc { get; init; }

    /// <summary>
    /// Contains the SubCategory objects, each of which describes the subcategories for a category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubCategories")]
    public IReadOnlyList<SubCategory>? SubCategories { get; init; }

    /// <summary>
    /// Get total number of rows
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalCount")]
    public int? TotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Category? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CategoryName.ValueEquals(other.CategoryName)
            && Description.ValueEquals(other.Description)
            && Service.ValueEquals(other.Service)
            && Active.ValueEquals(other.Active)
            && IsPrimary.ValueEquals(other.IsPrimary)
            && IsSecondary.ValueEquals(other.IsSecondary)
            && CreatedDateTimeUtc.ValueEquals(other.CreatedDateTimeUtc)
            && ModifiedDateTimeUtc.ValueEquals(other.ModifiedDateTimeUtc)
            && SubCategories.ValueEquals(other.SubCategories)
            && TotalCount.ValueEquals(other.TotalCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CategoryName);
        hash.AddValue(Description);
        hash.AddValue(Service);
        hash.AddValue(Active);
        hash.AddValue(IsPrimary);
        hash.AddValue(IsSecondary);
        hash.AddValue(CreatedDateTimeUtc);
        hash.AddValue(ModifiedDateTimeUtc);
        hash.AddValue(SubCategories);
        hash.AddValue(TotalCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
