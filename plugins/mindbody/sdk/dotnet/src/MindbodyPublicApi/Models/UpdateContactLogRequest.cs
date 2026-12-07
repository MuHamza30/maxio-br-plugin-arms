using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateContactLogRequest
{
    /// <summary>
    /// The ID of the contact log being updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is a test request and no data is inserted into the subscriber’s database.&lt;br /&gt;
    /// When <c>false</c>, the database is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// The ID of the staff member to whom the contact log is now being assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedToStaffId")]
    public long? AssignedToStaffId { get; init; }

    /// <summary>
    /// The contact log’s new text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Text")]
    public string? Text { get; init; }

    /// <summary>
    /// The name of the new person to be contacted by the assigned staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactName")]
    public string? ContactName { get; init; }

    /// <summary>
    /// The new date by which the assigned staff member should complete this contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FollowupByDate")]
    public DateTimeOffset? FollowupByDate { get; init; }

    /// <summary>
    /// The new method by which the client wants to be contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactMethod")]
    public string? ContactMethod { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the contact log is complete.
    /// When <c>false</c>, indicates the contact log isn’t complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsComplete")]
    public bool? IsComplete { get; init; }

    /// <summary>
    /// Contains information about the comments being updated or added to the contact log. Comments that have an ID of <c>0</c> are added to the contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Comments")]
    public IReadOnlyList<UpdateContactLogComment>? Comments { get; init; }

    /// <summary>
    /// Contains information about the contact logs types being assigned to the contact log, in addition to the contact log types that are already assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Types")]
    public IReadOnlyList<UpdateContactLogType>? Types { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateContactLogRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Test.ValueEquals(other.Test)
            && AssignedToStaffId.ValueEquals(other.AssignedToStaffId)
            && Text.ValueEquals(other.Text)
            && ContactName.ValueEquals(other.ContactName)
            && FollowupByDate.ValueEquals(other.FollowupByDate)
            && ContactMethod.ValueEquals(other.ContactMethod)
            && IsComplete.ValueEquals(other.IsComplete)
            && Comments.ValueEquals(other.Comments)
            && Types.ValueEquals(other.Types)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Test);
        hash.AddValue(AssignedToStaffId);
        hash.AddValue(Text);
        hash.AddValue(ContactName);
        hash.AddValue(FollowupByDate);
        hash.AddValue(ContactMethod);
        hash.AddValue(IsComplete);
        hash.AddValue(Comments);
        hash.AddValue(Types);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
