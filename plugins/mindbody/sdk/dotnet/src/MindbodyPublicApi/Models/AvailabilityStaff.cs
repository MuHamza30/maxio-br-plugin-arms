using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// The availability of a specific staff
/// </summary>
public record AvailabilityStaff
{
    /// <summary>
    /// Id of the availability
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Staff")]
    public StaffAvailability? Staff { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionType")]
    public SessionTypeAvailability? SessionType { get; init; }

    /// <summary>
    /// Availabilities program list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Programs")]
    public IReadOnlyList<ProgramAvailability>? Programs { get; init; }

    /// <summary>
    /// Availabilities start date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Availabilities end date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// Availabilities bookable end date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookableEndDateTime")]
    public DateTimeOffset? BookableEndDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public LocationWithBusinessId? Location { get; init; }

    /// <summary>
    /// Appointment prep time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrepTime")]
    public int? PrepTime { get; init; }

    /// <summary>
    /// Appointment finish time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FinishTime")]
    public int? FinishTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMasked")]
    public bool? IsMasked { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowPublic")]
    public bool? ShowPublic { get; init; }

    /// <summary>
    /// List of resource availabilities that can be booked with this session type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceAvailabilities")]
    public IReadOnlyList<ResourceAvailabilityAvailability>? ResourceAvailabilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AvailabilityStaff? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Staff.ValueEquals(other.Staff)
            && SessionType.ValueEquals(other.SessionType)
            && Programs.ValueEquals(other.Programs)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && BookableEndDateTime.ValueEquals(other.BookableEndDateTime)
            && Location.ValueEquals(other.Location)
            && PrepTime.ValueEquals(other.PrepTime)
            && FinishTime.ValueEquals(other.FinishTime)
            && IsMasked.ValueEquals(other.IsMasked)
            && ShowPublic.ValueEquals(other.ShowPublic)
            && ResourceAvailabilities.ValueEquals(other.ResourceAvailabilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Staff);
        hash.AddValue(SessionType);
        hash.AddValue(Programs);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(BookableEndDateTime);
        hash.AddValue(Location);
        hash.AddValue(PrepTime);
        hash.AddValue(FinishTime);
        hash.AddValue(IsMasked);
        hash.AddValue(ShowPublic);
        hash.AddValue(ResourceAvailabilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
