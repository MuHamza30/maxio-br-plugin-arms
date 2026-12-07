using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Get Categories Response Model
/// </summary>
public record GetCategoriesResponse
{
    /// <summary>
    /// Contains information about the pagination to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationResponse")]
    public PaginationResponse? PaginationResponse { get; init; }

    /// <summary>
    /// Contains the Category objects, each of which describes the categories for a site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Categories")]
    public IReadOnlyList<Category>? Categories { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCategoriesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaginationResponse.ValueEquals(other.PaginationResponse)
            && Categories.ValueEquals(other.Categories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaginationResponse);
        hash.AddValue(Categories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
