using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A Visit DTO with Waitlist Information
/// </summary>
public record VisitWithWaitlistInfo
{
    /// <summary>
    /// A Visit DTO with Waitlist Information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistInfo")]
    public VisitWaitlistInfo? WaitlistInfo { get; init; }

    /// <summary>
    /// The appointment’s ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentId")]
    public int? AppointmentId { get; init; }

    /// <summary>
    /// The gender of staff member with whom the client prefers to book appointments.
    ///
    /// Possible values are:
    /// * Female - Indicates that the client prefers to book appointments with female staff members.
    /// * Male - Indicates that the client prefers to book appointments with male staff members.
    /// * None - Indicates that the client does not have a staff member gender preference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentGenderPreference")]
    public AppointmentGenderPreference? AppointmentGenderPreference { get; init; }

    /// <summary>
    /// The status of the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentStatus")]
    public AppointmentStatus? AppointmentStatus { get; init; }

    /// <summary>
    /// The class ID that was used to retrieve the visits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public int? ClassId { get; init; }

    /// <summary>
    /// The ID of the client associated with the visit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// PhotoUrl for the client
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientPhotoUrl")]
    public string? ClientPhotoUrl { get; init; }

    /// <summary>
    /// The unique ID of the client associated with the visit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientUniqueId")]
    public long? ClientUniqueId { get; init; }

    /// <summary>
    /// The time this class is scheduled to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date and time the visit ends. The Public API returns UTC dates and times. For example, a class that occurs on June 25th, 2018 at 2:15PM (EST) appears as “2018-06-25T19:15:00Z” because EST is five hours behind UTC. Date time pairs always return in the format YYYY-MM-DDTHH:mm:ssZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The ID of the visit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// When included in the request, only records modified on or after the specified <c>LastModifiedDate</c> are included in the response. The Public API returns UTC dates and times. For example, a class that occurs on June 25th, 2018 at 2:15PM (EST) appears as “2018-06-25T19:15:00Z” because EST is five hours behind UTC. Date time pairs always return in the format YYYY-MM-DDTHH:mm:ssZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDateTime")]
    public DateTimeOffset? LastModifiedDateTime { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class has been <c>LateCancelled</c>.&lt;br /&gt;
    /// When <c>false</c>, indicates that the class has not been <c>LateCancelled</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LateCancelled")]
    public bool? LateCancelled { get; init; }

    /// <summary>
    /// The ID of the business where the visit is booked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The ID of the location where the visit took place or is to take place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// When <c>true</c>, the client can make up this session and a session is not deducted from the pricing option that was used to sign the client into the enrollment. When the client has the make-up session, a session is automatically removed from a pricing option that matches the service category of the enrollment and is within the same date range of the missed session.&lt;br /&gt;
    /// When <c>false</c>, the client cannot make up this session. See <see href="https://support.mindbodyonline.com/s/article/203259433-Enrollments-Make-ups?language=en_US">Enrollments: Make-ups</see> for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MakeUp")]
    public bool? MakeUp { get; init; }

    /// <summary>
    /// The name of the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The unique ID assigned to this pricing option when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public long? ServiceId { get; init; }

    /// <summary>
    /// The name of the pricing option at the site where it was purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// A service that is on a client's account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Service")]
    public ClientService? Service { get; init; }

    /// <summary>
    /// The ID of the pricing option at the site where it was purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public long? ProductId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has been signed in.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client has not been signed in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignedIn")]
    public bool? SignedIn { get; init; }

    /// <summary>
    /// The ID of the staff member who is teaching the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client signed up online.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client was signed up by a staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebSignup")]
    public bool? WebSignup { get; init; }

    /// <summary>
    /// The action taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionVariantHxzhiv? Action { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the class has been <c>Missed</c>.&lt;br /&gt;
    /// When <c>false</c>, indicates that the class has not been <c>Missed</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Missed")]
    public bool? Missed { get; init; }

    /// <summary>
    /// Indicates the Id of visit type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitType")]
    public int? VisitType { get; init; }

    /// <summary>
    /// Indicates the Id of type group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeGroup")]
    public int? TypeGroup { get; init; }

    /// <summary>
    /// Indicates the service type taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeTaken")]
    public string? TypeTaken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
