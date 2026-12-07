using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateClassEnrollmentScheduleRequest
{
    /// <summary>
    /// The class id, a block of schedules
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public int? ClassId { get; init; }

    /// <summary>
    /// Used only internally, overridden if sent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDescriptionId")]
    public int? ClassDescriptionId { get; init; }

    /// <summary>
    /// The location where the class is taking place
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Class start time (use null for TBD)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Class end time (ignored if StartTime is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Class start time (use null for TBD)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Class end time (ignored if StartTime is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Sunday (ignored if EndDate is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaySunday")]
    public bool? DaySunday { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Monday (ignored if EndDate is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayMonday")]
    public bool? DayMonday { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Tuesday (ignored if EndDate is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayTuesday")]
    public bool? DayTuesday { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Wednesday (ignored if EndDate is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayWednesday")]
    public bool? DayWednesday { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Thursday (ignored if EndDate is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayThursday")]
    public bool? DayThursday { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Friday (ignored if EndDate is null)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayFriday")]
    public bool? DayFriday { get; init; }

    /// <summary>
    /// (optional) - If the class occurs on Saturday (ignored if EndDate is null
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaySaturday")]
    public bool? DaySaturday { get; init; }

    /// <summary>
    /// The staff member teaching the class
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The staff pay rate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffPayRate")]
    public int? StaffPayRate { get; init; }

    /// <summary>
    /// (optional) - The room where the class is taking place
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public int? ResourceId { get; init; }

    /// <summary>
    /// How many people can attend
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCapacity")]
    public int? MaxCapacity { get; init; }

    /// <summary>
    /// How many people can signup online (if 0 clients cannot signup online)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCapacity")]
    public int? WebCapacity { get; init; }

    /// <summary>
    /// One of: PaymentRequired, BookAndPayLater, Free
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
    /// Allow clients to choose which sessions they'd like to sign up for
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowOpenEnrollment")]
    public bool? AllowOpenEnrollment { get; init; }

    /// <summary>
    /// Allow booking after the enrollment has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowDateForwardEnrollment")]
    public bool? AllowDateForwardEnrollment { get; init; }

    /// <summary>
    /// Whether or not to retain manual schedule changes within the date range
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainScheduleChanges")]
    public bool? RetainScheduleChanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
