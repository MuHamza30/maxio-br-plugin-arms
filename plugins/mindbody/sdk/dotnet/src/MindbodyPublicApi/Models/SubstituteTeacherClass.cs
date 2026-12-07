using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a single class instance. Used in SubstituteClassTeacher endpoint.
/// </summary>
public record SubstituteTeacherClass
{
    /// <summary>
    /// The class schedule ID of the requested class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleId")]
    public int? ClassScheduleId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public Location? Location { get; init; }

    /// <summary>
    /// The total number of bookings allowed in the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCapacity")]
    public int? MaxCapacity { get; init; }

    /// <summary>
    /// The total number of online bookings allowed in the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCapacity")]
    public int? WebCapacity { get; init; }

    /// <summary>
    /// The total number of clients who are booked into the class prior to this call being made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBooked")]
    public int? TotalBooked { get; init; }

    /// <summary>
    /// The total number of booked clients who are on the waiting list for the class prior to this call being made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBookedWaitlist")]
    public int? TotalBookedWaitlist { get; init; }

    /// <summary>
    /// The total number of bookings in the class made by online users, prior to this call being made. This property is the current number of bookings counted toward the <c>WebCapacity</c> limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebBooked")]
    public int? WebBooked { get; init; }

    /// <summary>
    /// Identifies the semester assigned to this class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SemesterId")]
    public int? SemesterId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class has been canceled.&lt;br /&gt;
    /// When <c>false</c>, indicates that the class has not been canceled and may still be bookable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsCanceled")]
    public bool? IsCanceled { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class is being taught by a substitute teacher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Substitute")]
    public bool? Substitute { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class is being shown to clients in consumer mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class has a waiting list and there is space available on the waiting list for another client.&lt;br /&gt;
    /// When <c>false</c>, indicates either that the class does not have a waiting list or there is no space available on the class waiting list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWaitlistAvailable")]
    public bool? IsWaitlistAvailable { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this class is should not be shown to clients when <c>IsCancelled</c> is <c>true</c>.&lt;br /&gt;
    /// When <c>false</c>, indicates that this class is should be shown to clients when <c>IsCancelled</c> is <c>true</c>.&lt;br /&gt;
    /// This property can be ignored when the <c>IsCancelled</c> property is <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HideCancel")]
    public bool? HideCancel { get; init; }

    /// <summary>
    /// The unique identifier of the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class can be booked.&lt;br /&gt;
    /// When <c>false</c>, that the class cannot be booked at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAvailable")]
    public bool? IsAvailable { get; init; }

    /// <summary>
    /// The date and time that this class is scheduled to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date and time when this class is scheduled to end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The last time the class was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDateTime")]
    public DateTimeOffset? LastModifiedDateTime { get; init; }

    /// <summary>
    /// Represents a class definition. The class meets at the start time, goes until the end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDescription")]
    public ClassDescription? ClassDescription { get; init; }

    /// <summary>
    /// The Staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Staff")]
    public Staff? Staff { get; init; }

    /// <summary>
    /// The URL for the pre-recorded live stream for the class if hosted on the mindbody virtual wellness platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualStreamLink")]
    public string? VirtualStreamLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
