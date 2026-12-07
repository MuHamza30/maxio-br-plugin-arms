using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Response model for POST PurchaseContract endpoint
/// </summary>
public record PurchaseContractResponse
{
    /// <summary>
    /// The ID of the client who is purchasing the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The Unique ID of the client who is purchasing the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// The ID of the location where the contract is being purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The ID of the general contract being purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractId")]
    public int? ContractId { get; init; }

    /// <summary>
    /// The ID of the specific contract being purchased by this specific client, not to be confused with the <c>ContractId</c>, which refers to a general contract that the business offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientContractId")]
    public int? ClientContractId { get; init; }

    /// <summary>
    /// Totals for the purchase
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Totals")]
    public PurchaseContractResponseTotals? Totals { get; init; }

    /// <summary>
    /// Contains information only if SCA challenge is indicated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentProcessingFailures")]
    public IReadOnlyList<PaymentProcessingFailure>? PaymentProcessingFailures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseContractResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && LocationId.ValueEquals(other.LocationId)
            && ContractId.ValueEquals(other.ContractId)
            && ClientContractId.ValueEquals(other.ClientContractId)
            && Totals.ValueEquals(other.Totals)
            && PaymentProcessingFailures.ValueEquals(other.PaymentProcessingFailures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(UniqueClientId);
        hash.AddValue(LocationId);
        hash.AddValue(ContractId);
        hash.AddValue(ClientContractId);
        hash.AddValue(Totals);
        hash.AddValue(PaymentProcessingFailures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
