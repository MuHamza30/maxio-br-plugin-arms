using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddClientToClassRequest
{
    /// <summary>
    /// The ID of the client who is being booked into the class
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the class into which the client is being booked
    /// </summary>
    [JsonPropertyName("ClassId")]
    public required int ClassId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that input information is validated, but not committed.&lt;br /&gt;
    /// When <c>false</c>, the information is committed and the database is affected.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, the client must have an active, usable pricing option on their account.&lt;br /&gt;
    /// When <c>false</c> or omitted, an active pricing option is not required to complete the client’s booking.&lt;br /&gt;
    /// <b>Note</b>: This parameter only applies when the booking is made with a client (consumer) user token.
    /// When the booking is made with a staff user token, it is ignored: if the client has no usable pricing option,
    /// the visit is booked as unpaid when the staff member has the "Make unpaid reservations" permission, and fails otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequirePayment")]
    public bool? RequirePayment { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be added to a specific class waiting list.&lt;br /&gt;
    /// When <c>false</c>, the client should not be added to the waiting list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Waitlist")]
    public bool? Waitlist { get; init; }

    /// <summary>
    /// When <c>true</c>, the subscriber’s configured Booking Confirmation automatic email is sent to the client. Note that an email is sent only if the client has an email address and automatic emails have been set up.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client does not receive emails.&lt;br /&gt;
    /// Default: <b>false</b>
    /// <b>Note</b>: When the Authorization header is passed and the SendEmail is set to <c>true</c>, then an email will be sent.
    /// When the Authorization header is passed and the SendEmail is set to <c>false</c>, then an email will not be sent.
    /// When the Authorization header is not passed and the SendEmail is set to either <c>true</c> or <c>false</c>, then an email will not be sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    /// <summary>
    /// The ID of the waiting list entry from which you are moving a client into a class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistEntryId")]
    public int? WaitlistEntryId { get; init; }

    /// <summary>
    /// The ID of the pricing option on the client’s account that you want to use to pay for this booking, if payment is required at the time of the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientServiceId")]
    public int? ClientServiceId { get; init; }

    /// <summary>
    /// When <c>true</c>, cross regional series are checked and used if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalBooking")]
    public bool? CrossRegionalBooking { get; init; }

    /// <summary>
    /// If the request is cross regional, use a purchased pricing option from this specified site. If omitted, an attempt is made to use an applicable pricing option from the local site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalBookingClientServiceSiteId")]
    public int? CrossRegionalBookingClientServiceSiteId { get; init; }

    /// <summary>
    /// The UniqueID of the client who is being booked into the class
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueId")]
    public long? UniqueId { get; init; }

    /// <summary>
    /// When provided, overrides whether the booking service attempts to automatically assign a Pick-a-Spot spot for the client.
    /// When omitted, Scheduling Domain determines whether to auto assign a spot from its settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAssignSpot")]
    public bool? AutoAssignSpot { get; init; }

    /// <summary>
    /// Applies only when <c>ClassId</c> belongs to a course/enrollment program.&lt;br /&gt;
    /// When <c>true</c>, the client is booked as a single-day <b>drop-in</b> on that course date (the booking is not marked as a course enrollment).&lt;br /&gt;
    /// When <c>false</c> or omitted, the existing behavior is preserved and the client is enrolled in the course.&lt;br /&gt;
    /// Has no effect on regular (non-course) classes, which are always drop-ins.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BookAsDropIn")]
    public bool? BookAsDropIn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
