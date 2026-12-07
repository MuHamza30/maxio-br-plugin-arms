using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a single class instance. The class meets at the start time, goes until the end time.
/// </summary>
public record ClassSchedule
{
    /// <summary>
    /// Contains information about a class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Classes")]
    public IReadOnlyList<Class>? Classes { get; init; }

    /// <summary>
    /// Contains information about clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Clients")]
    public IReadOnlyList<Client>? Clients { get; init; }

    /// <summary>
    /// A course.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Course")]
    public Course? Course { get; init; }

    /// <summary>
    /// The semester ID for the enrollment (if any).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SemesterId")]
    public int? SemesterId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class schedule or enrollment shows in consumer mode, has not started yet, and there is room in each of its classes. A class schedule or enrollment that allows open or date-forward enrollment is instead <c>true</c> while it still has classes remaining and an upcoming class has room.&lt;br /&gt;
    /// When <c>false</c>, indicates that either the class schedule or enrollment does not show in consumer mode, has already started (or, with open or date-forward enrollment, has no classes remaining), or there is no room in some of its classes.&lt;br /&gt;
    /// This is not the same as the "Show to public" setting: a schedule that has already started or has ended returns <c>false</c> even when it is shown to the public.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAvailable")]
    public bool? IsAvailable { get; init; }

    /// <summary>
    /// The unique ID of the class schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// Represents a class definition. The class meets at the start time, goes until the end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDescription")]
    public ClassDescription? ClassDescription { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Sundays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaySunday")]
    public bool? DaySunday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Mondays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayMonday")]
    public bool? DayMonday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Tuesdays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayTuesday")]
    public bool? DayTuesday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Wednesdays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayWednesday")]
    public bool? DayWednesday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Thursdays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayThursday")]
    public bool? DayThursday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Fridays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayFriday")]
    public bool? DayFriday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this schedule occurs on Saturdays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaySaturday")]
    public bool? DaySaturday { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the enrollment allows booking after the enrollment has started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowOpenEnrollment")]
    public bool? AllowOpenEnrollment { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this the enrollment shows in consumer mode, the enrollment has not started yet, and there is room in each class of the enrollment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowDateForwardEnrollment")]
    public bool? AllowDateForwardEnrollment { get; init; }

    /// <summary>
    /// The time this class schedule starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time this class schedule ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The date this class schedule starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date this class schedule ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The Staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Staff")]
    public Staff? Staff { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public Location? Location { get; init; }

    /// <summary>
    /// The class schedule recurrence type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrequencyType")]
    public FrequencyType? FrequencyType { get; init; }

    /// <summary>
    /// The interval between class schedule occurencies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrequencyInterval")]
    public int? FrequencyInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClassSchedule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Classes.ValueEquals(other.Classes)
            && Clients.ValueEquals(other.Clients)
            && Course.ValueEquals(other.Course)
            && SemesterId.ValueEquals(other.SemesterId)
            && IsAvailable.ValueEquals(other.IsAvailable)
            && Id.ValueEquals(other.Id)
            && ClassDescription.ValueEquals(other.ClassDescription)
            && DaySunday.ValueEquals(other.DaySunday)
            && DayMonday.ValueEquals(other.DayMonday)
            && DayTuesday.ValueEquals(other.DayTuesday)
            && DayWednesday.ValueEquals(other.DayWednesday)
            && DayThursday.ValueEquals(other.DayThursday)
            && DayFriday.ValueEquals(other.DayFriday)
            && DaySaturday.ValueEquals(other.DaySaturday)
            && AllowOpenEnrollment.ValueEquals(other.AllowOpenEnrollment)
            && AllowDateForwardEnrollment.ValueEquals(other.AllowDateForwardEnrollment)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && Staff.ValueEquals(other.Staff)
            && Location.ValueEquals(other.Location)
            && FrequencyType.ValueEquals(other.FrequencyType)
            && FrequencyInterval.ValueEquals(other.FrequencyInterval)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Classes);
        hash.AddValue(Clients);
        hash.AddValue(Course);
        hash.AddValue(SemesterId);
        hash.AddValue(IsAvailable);
        hash.AddValue(Id);
        hash.AddValue(ClassDescription);
        hash.AddValue(DaySunday);
        hash.AddValue(DayMonday);
        hash.AddValue(DayTuesday);
        hash.AddValue(DayWednesday);
        hash.AddValue(DayThursday);
        hash.AddValue(DayFriday);
        hash.AddValue(DaySaturday);
        hash.AddValue(AllowOpenEnrollment);
        hash.AddValue(AllowDateForwardEnrollment);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(Staff);
        hash.AddValue(Location);
        hash.AddValue(FrequencyType);
        hash.AddValue(FrequencyInterval);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
