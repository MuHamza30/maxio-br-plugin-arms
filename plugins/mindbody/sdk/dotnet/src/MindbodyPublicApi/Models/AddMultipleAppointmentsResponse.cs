using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents the response for adding multiple appointments.
/// </summary>
public record AddMultipleAppointmentsResponse
{
    /// <summary>
    /// Contains information about the created appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddAppointmentOutcomes")]
    public IReadOnlyList<AddAppointmentOutcome>? AddAppointmentOutcomes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddMultipleAppointmentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddAppointmentOutcomes.ValueEquals(other.AddAppointmentOutcomes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddAppointmentOutcomes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
