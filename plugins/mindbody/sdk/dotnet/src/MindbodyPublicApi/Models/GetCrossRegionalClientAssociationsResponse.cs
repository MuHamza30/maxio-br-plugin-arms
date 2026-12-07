using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetCrossRegionalClientAssociationsResponse
{
    /// <summary>
    /// Contains information about the pagination to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationResponse")]
    public PaginationResponse? PaginationResponse { get; init; }

    /// <summary>
    /// Contains information about the client’s cross regional associations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalClientAssociations")]
    public IReadOnlyList<CrossRegionalClientAssociation>? CrossRegionalClientAssociations { get; init; }

    /// <summary>
    /// The number of distinct sites this client is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAssociatedSites")]
    public int? TotalAssociatedSites { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCrossRegionalClientAssociationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaginationResponse.ValueEquals(other.PaginationResponse)
            && CrossRegionalClientAssociations.ValueEquals(other.CrossRegionalClientAssociations)
            && TotalAssociatedSites.ValueEquals(other.TotalAssociatedSites)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaginationResponse);
        hash.AddValue(CrossRegionalClientAssociations);
        hash.AddValue(TotalAssociatedSites);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
