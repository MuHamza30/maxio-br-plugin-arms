using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a single event (service) within an itinerary-based appointment booking.
/// </summary>
public record ItineraryEventRequest
{
    /// <summary>
    /// The session type (service) associated with this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The start date and time of this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The duration of the event in minutes. If not provided or 0, the service's default duration is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// Any notes specific to this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member was requested specifically by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffRequested")]
    public bool? StaffRequested { get; init; }

    /// <summary>
    /// The ID of the staff member for this event. Optional if using waitlist or if staff assignment is flexible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// A list of resource IDs (rooms, equipment) to associate with this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIds")]
    public IReadOnlyList<int>? ResourceIds { get; init; }

    /// <summary>
    /// A list of add-on services attached to this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOns")]
    public IReadOnlyList<ItineraryAddOn>? AddOns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ItineraryEventRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionTypeId.ValueEquals(other.SessionTypeId)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && Duration.ValueEquals(other.Duration)
            && Notes.ValueEquals(other.Notes)
            && StaffRequested.ValueEquals(other.StaffRequested)
            && StaffId.ValueEquals(other.StaffId)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && AddOns.ValueEquals(other.AddOns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionTypeId);
        hash.AddValue(StartDateTime);
        hash.AddValue(Duration);
        hash.AddValue(Notes);
        hash.AddValue(StaffRequested);
        hash.AddValue(StaffId);
        hash.AddValue(ResourceIds);
        hash.AddValue(AddOns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
