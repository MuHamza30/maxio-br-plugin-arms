using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetUnavailabilitiesResponse
{
    /// <summary>
    /// Contains information about the pagination to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationResponse")]
    public PaginationResponse? PaginationResponse { get; init; }

    /// <summary>
    /// Contains information about unavailabilities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unavailabilities")]
    public IReadOnlyList<UnavailabilityPlain>? Unavailabilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetUnavailabilitiesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaginationResponse.ValueEquals(other.PaginationResponse)
            && Unavailabilities.ValueEquals(other.Unavailabilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaginationResponse);
        hash.AddValue(Unavailabilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
