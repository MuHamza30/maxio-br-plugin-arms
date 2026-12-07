using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about an appointment creation outcome.
/// </summary>
public record AddAppointmentOutcome
{
    /// <summary>
    /// Contains information about an appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Appointment")]
    public Appointment? Appointment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Error")]
    public ApiErrorModel? Error { get; init; }

    /// <summary>
    /// Represents a request to add a new appointment, including details such as client information, appointment timing, location, and additional preferences.
    /// Supports two models: the legacy model (using SessionTypeId, StaffId, StartDateTime at the root level) or the itinerary model (using ItineraryEvents).
    /// Only one model can be used per request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Request")]
    public AddAppointmentRequest? Request { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
