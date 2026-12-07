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
public record Class
{
    /// <summary>
    /// The ID used to retrieve the class schedule for the desired class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleId")]
    public int? ClassScheduleId { get; init; }

    /// <summary>
    /// Contains information about visits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Visits")]
    public IReadOnlyList<Visit>? Visits { get; init; }

    /// <summary>
    /// Contains information about clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Clients")]
    public IReadOnlyList<Client>? Clients { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public Location? Location { get; init; }

    /// <summary>
    /// Contains information about resources, such as rooms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resource")]
    public ResourceSlim? Resource { get; init; }

    /// <summary>
    /// The maximum number of clients allowed in the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCapacity")]
    public int? MaxCapacity { get; init; }

    /// <summary>
    /// The maximum number of clients allowed to sign up online for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCapacity")]
    public int? WebCapacity { get; init; }

    /// <summary>
    /// The total number of clients booked in the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBooked")]
    public int? TotalBooked { get; init; }

    /// <summary>
    /// The total number of clients signed into the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalSignedIn")]
    public int? TotalSignedIn { get; init; }

    /// <summary>
    /// The total number of booked clients on the waiting list for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBookedWaitlist")]
    public int? TotalBookedWaitlist { get; init; }

    /// <summary>
    /// The total number of clients who signed up online for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebBooked")]
    public int? WebBooked { get; init; }

    /// <summary>
    /// The ID of the semester that the class is a part of, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SemesterId")]
    public int? SemesterId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class has been cancelled.&lt;br /&gt;
    /// When <c>false</c>, indicates that the class has not been cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsCanceled")]
    public bool? IsCanceled { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class is being taught by a substitute teacher.&lt;br /&gt;
    /// When <c>false</c>, indicates that the class is being taught by its regular teacher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Substitute")]
    public bool? Substitute { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class is shown to clients when in consumer mode.&lt;br /&gt;
    /// When <c>false</c>, indicates that the class is not shown to clients when in consumer mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the clients can be placed on a waiting list for the class.&lt;br /&gt;
    /// When <c>false</c>, indicates that the clients cannot be placed on a waiting list for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWaitlistAvailable")]
    public bool? IsWaitlistAvailable { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client with the given <c>ClientId</c> is enrolled in this class.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client with the given <c>ClientId</c> is not enrolled in this class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsEnrolled")]
    public bool? IsEnrolled { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this class is hidden when cancelled.&lt;br /&gt;
    /// When <c>false</c>, indicates that this class is not hidden when cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HideCancel")]
    public bool? HideCancel { get; init; }

    /// <summary>
    /// The unique identifier for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client with the given client ID can book this class.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client with the given client ID cannot book this class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAvailable")]
    public bool? IsAvailable { get; init; }

    /// <summary>
    /// The time this class is scheduled to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The time this class is scheduled to end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The last time this class was modified.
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
    /// The booking window for registration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookingWindow")]
    public BookingWindow? BookingWindow { get; init; }

    /// <summary>
    /// Contains the booking’s payment status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookingStatus")]
    public BookingStatus? BookingStatus { get; init; }

    /// <summary>
    /// The link to the Mindbody-hosted live stream for the class. This is <c>null</c> when no live stream is configured for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualStreamLink")]
    public string? VirtualStreamLink { get; init; }

    /// <summary>
    /// The maximum number allowed on the waiting list for the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitListSize")]
    public int? WaitListSize { get; init; }

    /// <summary>
    /// Notes for the class
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassNotes")]
    public string? ClassNotes { get; init; }

    /// <summary>
    /// The class instance theme name.&lt;br /&gt;
    /// The theme name is free optional custom name suffix which can be added to highlight the class instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThemeName")]
    public string? ThemeName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Class? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassScheduleId.ValueEquals(other.ClassScheduleId)
            && Visits.ValueEquals(other.Visits)
            && Clients.ValueEquals(other.Clients)
            && Location.ValueEquals(other.Location)
            && Resource.ValueEquals(other.Resource)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && WebCapacity.ValueEquals(other.WebCapacity)
            && TotalBooked.ValueEquals(other.TotalBooked)
            && TotalSignedIn.ValueEquals(other.TotalSignedIn)
            && TotalBookedWaitlist.ValueEquals(other.TotalBookedWaitlist)
            && WebBooked.ValueEquals(other.WebBooked)
            && SemesterId.ValueEquals(other.SemesterId)
            && IsCanceled.ValueEquals(other.IsCanceled)
            && Substitute.ValueEquals(other.Substitute)
            && Active.ValueEquals(other.Active)
            && IsWaitlistAvailable.ValueEquals(other.IsWaitlistAvailable)
            && IsEnrolled.ValueEquals(other.IsEnrolled)
            && HideCancel.ValueEquals(other.HideCancel)
            && Id.ValueEquals(other.Id)
            && IsAvailable.ValueEquals(other.IsAvailable)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && LastModifiedDateTime.ValueEquals(other.LastModifiedDateTime)
            && ClassDescription.ValueEquals(other.ClassDescription)
            && Staff.ValueEquals(other.Staff)
            && BookingWindow.ValueEquals(other.BookingWindow)
            && BookingStatus.ValueEquals(other.BookingStatus)
            && VirtualStreamLink.ValueEquals(other.VirtualStreamLink)
            && WaitListSize.ValueEquals(other.WaitListSize)
            && ClassNotes.ValueEquals(other.ClassNotes)
            && ThemeName.ValueEquals(other.ThemeName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassScheduleId);
        hash.AddValue(Visits);
        hash.AddValue(Clients);
        hash.AddValue(Location);
        hash.AddValue(Resource);
        hash.AddValue(MaxCapacity);
        hash.AddValue(WebCapacity);
        hash.AddValue(TotalBooked);
        hash.AddValue(TotalSignedIn);
        hash.AddValue(TotalBookedWaitlist);
        hash.AddValue(WebBooked);
        hash.AddValue(SemesterId);
        hash.AddValue(IsCanceled);
        hash.AddValue(Substitute);
        hash.AddValue(Active);
        hash.AddValue(IsWaitlistAvailable);
        hash.AddValue(IsEnrolled);
        hash.AddValue(HideCancel);
        hash.AddValue(Id);
        hash.AddValue(IsAvailable);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(LastModifiedDateTime);
        hash.AddValue(ClassDescription);
        hash.AddValue(Staff);
        hash.AddValue(BookingWindow);
        hash.AddValue(BookingStatus);
        hash.AddValue(VirtualStreamLink);
        hash.AddValue(WaitListSize);
        hash.AddValue(ClassNotes);
        hash.AddValue(ThemeName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
