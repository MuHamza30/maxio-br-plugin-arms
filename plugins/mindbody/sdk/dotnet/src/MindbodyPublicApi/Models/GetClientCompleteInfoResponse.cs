using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the requested client.
/// </summary>
public record GetClientCompleteInfoResponse
{
    /// <summary>
    /// A Client DTO with Suspension Information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Client")]
    public ClientWithSuspensionInfo? Client { get; init; }

    /// <summary>
    /// Contains information about client pricing options, including activation behavior details.
    /// Each item includes ActivationType and CannotPayForClassesBeforeActivation fields
    /// to help determine booking eligibility based on the pricing option's activation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientServices")]
    public IReadOnlyList<ClientServiceWithActivationType>? ClientServices { get; init; }

    /// <summary>
    /// Contains information about client contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientContracts")]
    public IReadOnlyList<ClientContract>? ClientContracts { get; init; }

    /// <summary>
    /// Contains information about client Memberships.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientMemberships")]
    public IReadOnlyList<ClientMembership>? ClientMemberships { get; init; }

    /// <summary>
    /// Contains information about client arrival services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientArrivals")]
    public IReadOnlyList<ClientArrival>? ClientArrivals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetClientCompleteInfoResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Client.ValueEquals(other.Client)
            && ClientServices.ValueEquals(other.ClientServices)
            && ClientContracts.ValueEquals(other.ClientContracts)
            && ClientMemberships.ValueEquals(other.ClientMemberships)
            && ClientArrivals.ValueEquals(other.ClientArrivals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Client);
        hash.AddValue(ClientServices);
        hash.AddValue(ClientContracts);
        hash.AddValue(ClientMemberships);
        hash.AddValue(ClientArrivals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
