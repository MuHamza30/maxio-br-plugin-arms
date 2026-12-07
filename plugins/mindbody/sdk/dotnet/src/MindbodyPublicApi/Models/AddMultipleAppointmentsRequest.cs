using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request to add multiple appointments.
/// </summary>
public record AddMultipleAppointmentsRequest
{
    /// <summary>
    /// List of appointment requests to be added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddAppointmentRequests")]
    public IReadOnlyList<AddAppointmentRequest>? AddAppointmentRequests { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddMultipleAppointmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddAppointmentRequests.ValueEquals(other.AddAppointmentRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddAppointmentRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
