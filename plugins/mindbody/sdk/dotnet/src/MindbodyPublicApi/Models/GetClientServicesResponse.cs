using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains the response for the GetClientServices endpoint.
/// </summary>
public record GetClientServicesResponse
{
    /// <summary>
    /// Contains information about the pagination to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationResponse")]
    public PaginationResponse? PaginationResponse { get; init; }

    /// <summary>
    /// Contains information about client pricing options, including activation behavior details.
    /// Each item includes ActivationType and CannotPayForClassesBeforeActivation fields
    /// to help determine booking eligibility based on the pricing option's activation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientServices")]
    public IReadOnlyList<ClientServiceWithActivationType>? ClientServices { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetClientServicesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaginationResponse.ValueEquals(other.PaginationResponse)
            && ClientServices.ValueEquals(other.ClientServices)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaginationResponse);
        hash.AddValue(ClientServices);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
