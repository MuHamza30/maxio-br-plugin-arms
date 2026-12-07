using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Add Staff Availability/Unavailability Schedule
/// </summary>
public record AddStaffAvailabilityRequest
{
    /// <summary>
    /// The ID of the staff member that availability or unavailability will be added.
    /// </summary>
    [JsonPropertyName("StaffId")]
    public required long StaffId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that availability will be added, &lt;br /&gt;
    /// When <c>false</c>, indicates that unavailability will be added.
    /// </summary>
    [JsonPropertyName("IsAvailability")]
    public required bool IsAvailability { get; init; }

    /// <summary>
    /// The description of the unavailability, ex. Lunch, Vacation. Required if IsAvailability passed as <c>false</c>.
    /// Omit if IsAvailability passed as <c>true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of program IDs. Must be a valid active schedulable Program ID. Required if IsAvailability passed as <c>true</c>.
    /// Omit if IsAvailability passed as <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// The ID of the location where the availability is added. Required if IsAvailability passed as <c>true</c>.
    /// Omit if IsAvailability passed as <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The days of the week. Must contain at least one of the following Sunday, Monday, Tuesday etc.
    /// </summary>
    [JsonPropertyName("DaysOfWeek")]
    public required IReadOnlyList<string> DaysOfWeek
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time of the schedule. Must be in HH:MM:SS format.
    /// </summary>
    [JsonPropertyName("StartTime")]
    [RegularExpression("^(?:(?:([01]?\\d|2[0-3]):)?([0-5]?\\d):)?([0-5]?\\d)$")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end time of the schedule. Must be in HH:MM:SS format.
    /// </summary>
    [JsonPropertyName("EndTime")]
    [RegularExpression("^(?:(?:([01]?\\d|2[0-3]):)?([0-5]?\\d):)?([0-5]?\\d)$")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start date of the schedule. Must be in YYYY-MM-DD format.
    /// </summary>
    [JsonPropertyName("StartDate")]
    [RegularExpression("^\\d{4}-((0\\d)|(1[012]))-(([012]\\d)|3[01])$")]
    public required string StartDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end date of the schedule. Must be in YYYY-MM-DD format.
    /// </summary>
    [JsonPropertyName("EndDate")]
    [RegularExpression("^\\d{4}-((0\\d)|(1[012]))-(([012]\\d)|3[01])$")]
    public required string EndDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of availability or unavailability. Possible values are:
    /// * Masked
    /// * Hidden
    /// * Public
    ///
    /// Default: Public
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddStaffAvailabilityRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StaffId.ValueEquals(other.StaffId)
            && IsAvailability.ValueEquals(other.IsAvailability)
            && Description.ValueEquals(other.Description)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && LocationId.ValueEquals(other.LocationId)
            && DaysOfWeek.ValueEquals(other.DaysOfWeek)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StaffId);
        hash.AddValue(IsAvailability);
        hash.AddValue(Description);
        hash.AddValue(ProgramIds);
        hash.AddValue(LocationId);
        hash.AddValue(DaysOfWeek);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
