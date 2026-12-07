using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the get PickASpot class response.
/// </summary>
public record GetPickASpotClassResponse
{
    /// <summary>
    /// Contains information about the PickASpot classes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("classes")]
    public IReadOnlyList<PickASpotClass>? Classes { get; init; }

    /// <summary>
    /// Contains information about the pagination used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagination")]
    public PaginationModel? Pagination { get; init; }

    /// <summary>
    /// Contains information about the response message detail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseDetails")]
    public ResponseDetails? ResponseDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPickASpotClassResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Classes.ValueEquals(other.Classes)
            && Pagination.ValueEquals(other.Pagination)
            && ResponseDetails.ValueEquals(other.ResponseDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Classes);
        hash.AddValue(Pagination);
        hash.AddValue(ResponseDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
