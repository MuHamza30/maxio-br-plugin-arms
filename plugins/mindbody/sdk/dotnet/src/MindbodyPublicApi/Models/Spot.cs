using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the spot details.
/// </summary>
public record Spot
{
    /// <summary>
    /// Contains information about the collection of reserved spot numbers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedSpotNumbers")]
    public IReadOnlyList<int>? ReservedSpotNumbers { get; init; }

    /// <summary>
    /// Contains information about the collection of available spot numbers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableSpotNumbers")]
    public IReadOnlyList<int>? AvailableSpotNumbers { get; init; }

    /// <summary>
    /// Contains information about the collection of Unavailable spot numbers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnavailableSpotNumbers")]
    public IReadOnlyList<int>? UnavailableSpotNumbers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Spot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservedSpotNumbers.ValueEquals(other.ReservedSpotNumbers)
            && AvailableSpotNumbers.ValueEquals(other.AvailableSpotNumbers)
            && UnavailableSpotNumbers.ValueEquals(other.UnavailableSpotNumbers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservedSpotNumbers);
        hash.AddValue(AvailableSpotNumbers);
        hash.AddValue(UnavailableSpotNumbers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
