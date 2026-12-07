using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents an add-on service for an itinerary-based appointment booking.
/// </summary>
public record ItineraryAddOn
{
    /// <summary>
    /// The unique identifier for the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The session type associated with the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The start date and time of this add-on.
    /// If not provided, the parent appointment's start time will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The duration of the add-on in minutes.
    /// If not provided or 0, the parent appointment's duration will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationOverrideInMinutes")]
    public int? DurationOverrideInMinutes { get; init; }

    /// <summary>
    /// The resources (staff and/or rooms) assigned to this add-on.
    /// If no staff resource is provided, the parent appointment's staff will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<AppointmentResourceInfo>? Resources { get; init; }

    /// <summary>
    /// Notes for the add-on appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ItineraryAddOn? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && StartTime.ValueEquals(other.StartTime)
            && DurationOverrideInMinutes.ValueEquals(other.DurationOverrideInMinutes)
            && Resources.ValueEquals(other.Resources)
            && Notes.ValueEquals(other.Notes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SessionTypeId);
        hash.AddValue(StartTime);
        hash.AddValue(DurationOverrideInMinutes);
        hash.AddValue(Resources);
        hash.AddValue(Notes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
