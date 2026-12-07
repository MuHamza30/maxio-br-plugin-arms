using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Add Client To Enrollment Request Model
/// </summary>
public record AddClientToEnrollmentRequest
{
    /// <summary>
    /// The client IDs of the clients to add to the specified enrollments.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The class schedule IDs of the enrollments to add the clients to. The ClassScheduleId can be found in GetEnrollments as the EnrollmentId.
    /// </summary>
    [JsonPropertyName("ClassScheduleId")]
    public required int ClassScheduleId { get; init; }

    /// <summary>
    /// Enroll the clients from this date forward. <c>EnrollDateForward</c> takes priority over open enrollment.
    /// Default: <b>null</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnrollDateForward")]
    public DateTimeOffset? EnrollDateForward { get; init; }

    /// <summary>
    /// Enroll for selected dates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnrollOpen")]
    public IReadOnlyList<DateTimeOffset>? EnrollOpen { get; init; }

    /// <summary>
    /// When <c>true</c>, input information is validated, but not committed.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be sent an email. An email is only sent if the client has an email address and automatic emails have been set up. &lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    /// <summary>
    /// When <c>true</c>, the client is added to a specific enrollments waiting list.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Waitlist")]
    public bool? Waitlist { get; init; }

    /// <summary>
    /// The waiting list entry to add. Used to add a client to an enrollment from a waiting list entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistEntryId")]
    public int? WaitlistEntryId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddClientToEnrollmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && ClassScheduleId.ValueEquals(other.ClassScheduleId)
            && EnrollDateForward.ValueEquals(other.EnrollDateForward)
            && EnrollOpen.ValueEquals(other.EnrollOpen)
            && Test.ValueEquals(other.Test)
            && SendEmail.ValueEquals(other.SendEmail)
            && Waitlist.ValueEquals(other.Waitlist)
            && WaitlistEntryId.ValueEquals(other.WaitlistEntryId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(ClassScheduleId);
        hash.AddValue(EnrollDateForward);
        hash.AddValue(EnrollOpen);
        hash.AddValue(Test);
        hash.AddValue(SendEmail);
        hash.AddValue(Waitlist);
        hash.AddValue(WaitlistEntryId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
