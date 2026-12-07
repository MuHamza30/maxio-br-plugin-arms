using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Response for the GetAlternativePaymentMethods method.
/// </summary>
public record GetAlternativePaymentMethodsResponse
{
    /// <summary>
    /// Contains information about the alternative payment methods.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentMethods")]
    public IReadOnlyList<AlternativePaymentMethod>? PaymentMethods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAlternativePaymentMethodsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaymentMethods.ValueEquals(other.PaymentMethods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaymentMethods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
