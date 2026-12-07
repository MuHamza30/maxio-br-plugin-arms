using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A staff availability entry
/// </summary>
public record Availability
{
    /// <summary>
    /// The ID of the availability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The Staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Staff")]
    public Staff? Staff { get; init; }

    /// <summary>
    /// SessionType contains information about the session types in a business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionType")]
    public SessionType? SessionType { get; init; }

    /// <summary>
    /// Contains information about the programs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Programs")]
    public IReadOnlyList<Program>? Programs { get; init; }

    /// <summary>
    /// The date and time the availability starts in the site local time zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date and time the availability ends in the site local time zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The time of day that the last appointment can start in the site local time zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookableEndDateTime")]
    public DateTimeOffset? BookableEndDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public Location? Location { get; init; }

    /// <summary>
    /// Prep time in minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrepTime")]
    public int? PrepTime { get; init; }

    /// <summary>
    /// Finish time in minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FinishTime")]
    public int? FinishTime { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member's name for availabilty is masked.
    /// When <c>false</c>, indicates that the staff member's name for availabilty is not masked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMasked")]
    public bool? IsMasked { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the schedule is shown to the clients.
    /// When <c>false</c>, indicates that the schedule is hidden from the clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowPublic")]
    public bool? ShowPublic { get; init; }

    /// <summary>
    /// Contains information about resources availability for the specified session type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceAvailabilities")]
    public IReadOnlyList<ResourceAvailability>? ResourceAvailabilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Availability? other)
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
