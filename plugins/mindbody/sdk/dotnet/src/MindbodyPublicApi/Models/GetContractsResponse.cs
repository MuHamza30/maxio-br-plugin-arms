using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetContractsResponse
{
    /// <summary>
    /// Contains information about the pagination to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationResponse")]
    public PaginationResponse? PaginationResponse { get; init; }

    /// <summary>
    /// Contains information about each contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Contracts")]
    public IReadOnlyList<Contract>? Contracts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetContractsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaginationResponse.ValueEquals(other.PaginationResponse)
            && Contracts.ValueEquals(other.Contracts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaginationResponse);
        hash.AddValue(Contracts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
