using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record WaitlistEntry
{
    /// <summary>
    /// The date of the class or enrollment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDate")]
    public DateTimeOffset? ClassDate { get; init; }

    /// <summary>
    /// The ID of the class or enrollment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public long? ClassId { get; init; }

    /// <summary>
    /// Represents a single class instance. The class meets at the start time, goes until the end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassSchedule")]
    public ClassSchedule? ClassSchedule { get; init; }

    /// <summary>
    /// The Client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Client")]
    public Client? Client { get; init; }

    /// <summary>
    /// If the waiting list entry was created for an enrollment, this is the date on or after which the client can be added to the enrollment from the waitlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnrollmentDateForward")]
    public DateTimeOffset? EnrollmentDateForward { get; init; }

    /// <summary>
    /// The ID of the waiting list entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The date and time that the request to be on the waiting list was made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestDateTime")]
    public DateTimeOffset? RequestDateTime { get; init; }

    /// <summary>
    /// The ID of the visit that is associated with the waiting list entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitRefNo")]
    public int? VisitRefNo { get; init; }

    /// <summary>
    /// If <c>true</c>, the entry on the waiting list was requested online.&lt;br /&gt;
    /// If <c>false</c>, the entry on the waiting list was requested off-line, for example in person or by phone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Web")]
    public bool? Web { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
