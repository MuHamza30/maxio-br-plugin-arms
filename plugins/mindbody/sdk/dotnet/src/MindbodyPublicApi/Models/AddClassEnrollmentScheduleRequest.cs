using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddClassEnrollmentScheduleRequest
{
    /// <summary>
    /// The Id of the class/enrollment description. This can be found in GetClassDescriptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDescriptionId")]
    public int? ClassDescriptionId { get; init; }

    /// <summary>
    /// The Location Id of the enrollment schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The start date of the enrollment schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The end date of the enrollment schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Enrollment start time (use null or omit for TBD).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Enrollment end time (ignored if StartTime is null or omitted).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// If the enrollment occurs on Sunday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaySunday")]
    public bool? DaySunday { get; init; }

    /// <summary>
    /// If the enrollment occurs on Monday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayMonday")]
    public bool? DayMonday { get; init; }

    /// <summary>
    /// If the enrollment occurs on Tuesday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayTuesday")]
    public bool? DayTuesday { get; init; }

    /// <summary>
    /// If the enrollment occurs on Wednesday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayWednesday")]
    public bool? DayWednesday { get; init; }

    /// <summary>
    /// If the enrollment occurs on Thursday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayThursday")]
    public bool? DayThursday { get; init; }

    /// <summary>
    /// If the enrollment occurs on Friday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayFriday")]
    public bool? DayFriday { get; init; }

    /// <summary>
    /// If the enrollment occurs on Saturday(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaySaturday")]
    public bool? DaySaturday { get; init; }

    /// <summary>
    /// The staff member teaching the enrollment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The staff pay rate. Must be between 1-21.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffPayRate")]
    public int? StaffPayRate { get; init; }

    /// <summary>
    /// The room where the enrollment is taking place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public int? ResourceId { get; init; }

    /// <summary>
    /// How many people can attend.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCapacity")]
    public int? MaxCapacity { get; init; }

    /// <summary>
    /// How many people can signup online.
    /// Default: <b>0</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCapacity")]
    public int? WebCapacity { get; init; }

    /// <summary>
    /// How many people can waitlist.
    /// Default:<b>0</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistCapacity")]
    public int? WaitlistCapacity { get; init; }

    /// <summary>
    /// One of: PaymentRequired, BookAndPayLater, Free
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookingStatus")]
    public string? BookingStatus { get; init; }

    /// <summary>
    /// Allow clients to choose which sessions they’d like to sign up for.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowOpenEnrollment")]
    public bool? AllowOpenEnrollment { get; init; }

    /// <summary>
    /// Allow booking after the enrollment has started.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowDateForwardEnrollment")]
    public bool? AllowDateForwardEnrollment { get; init; }

    /// <summary>
    /// Pricing Options for this schedule
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingOptionsProductIds")]
    public IReadOnlyList<int>? PricingOptionsProductIds { get; init; }

    /// <summary>
    /// Allow clients to see this schedule
    /// Default: <b>true</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowToPublic")]
    public bool? ShowToPublic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddClassEnrollmentScheduleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassDescriptionId.ValueEquals(other.ClassDescriptionId)
            && LocationId.ValueEquals(other.LocationId)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && DaySunday.ValueEquals(other.DaySunday)
            && DayMonday.ValueEquals(other.DayMonday)
            && DayTuesday.ValueEquals(other.DayTuesday)
            && DayWednesday.ValueEquals(other.DayWednesday)
            && DayThursday.ValueEquals(other.DayThursday)
            && DayFriday.ValueEquals(other.DayFriday)
            && DaySaturday.ValueEquals(other.DaySaturday)
            && StaffId.ValueEquals(other.StaffId)
            && StaffPayRate.ValueEquals(other.StaffPayRate)
            && ResourceId.ValueEquals(other.ResourceId)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && WebCapacity.ValueEquals(other.WebCapacity)
            && WaitlistCapacity.ValueEquals(other.WaitlistCapacity)
            && BookingStatus.ValueEquals(other.BookingStatus)
            && AllowOpenEnrollment.ValueEquals(other.AllowOpenEnrollment)
            && AllowDateForwardEnrollment.ValueEquals(other.AllowDateForwardEnrollment)
            && PricingOptionsProductIds.ValueEquals(other.PricingOptionsProductIds)
            && ShowToPublic.ValueEquals(other.ShowToPublic)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassDescriptionId);
        hash.AddValue(LocationId);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(DaySunday);
        hash.AddValue(DayMonday);
        hash.AddValue(DayTuesday);
        hash.AddValue(DayWednesday);
        hash.AddValue(DayThursday);
        hash.AddValue(DayFriday);
        hash.AddValue(DaySaturday);
        hash.AddValue(StaffId);
        hash.AddValue(StaffPayRate);
        hash.AddValue(ResourceId);
        hash.AddValue(MaxCapacity);
        hash.AddValue(WebCapacity);
        hash.AddValue(WaitlistCapacity);
        hash.AddValue(BookingStatus);
        hash.AddValue(AllowOpenEnrollment);
        hash.AddValue(AllowDateForwardEnrollment);
        hash.AddValue(PricingOptionsProductIds);
        hash.AddValue(ShowToPublic);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
