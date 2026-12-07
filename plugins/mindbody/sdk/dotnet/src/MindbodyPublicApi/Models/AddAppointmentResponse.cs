using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddAppointmentResponse
{
    /// <summary>
    /// Contains information about an appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Appointment")]
    public Appointment? Appointment { get; init; }

    /// <summary>
    /// Contains information about the itinerary appointment. Only present if the request was made using the itinerary model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Itinerary")]
    public IReadOnlyList<ItineraryEvent>? Itinerary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddAppointmentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Appointment.ValueEquals(other.Appointment)
            && Itinerary.ValueEquals(other.Itinerary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Appointment);
        hash.AddValue(Itinerary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
