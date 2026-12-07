using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// This is the request class for the get sales reps API
/// </summary>
public record GetSalesRepsRequest
{
    /// <summary>
    /// This is the list of the sales rep numbers for which the salesrep data will be fetched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesRepNumbers")]
    public IReadOnlyList<int>? SalesRepNumbers { get; init; }

    /// <summary>
    /// When <c>true</c>, will return only active reps data.
    /// Default : <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveOnly")]
    public bool? ActiveOnly { get; init; }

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

    public virtual bool Equals(GetSalesRepsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SalesRepNumbers.ValueEquals(other.SalesRepNumbers)
            && ActiveOnly.ValueEquals(other.ActiveOnly)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SalesRepNumbers);
        hash.AddValue(ActiveOnly);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
