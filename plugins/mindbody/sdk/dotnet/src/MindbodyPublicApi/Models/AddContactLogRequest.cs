using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddContactLogRequest
{
    /// <summary>
    /// The ID of the client whose contact log is being added.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the staff member to whom the contact log is assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedToStaffId")]
    public long? AssignedToStaffId { get; init; }

    /// <summary>
    /// The body of the contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Text")]
    public string? Text { get; init; }

    /// <summary>
    /// The date by which the assigned staff member should complete this contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FollowupByDate")]
    public DateTimeOffset? FollowupByDate { get; init; }

    /// <summary>
    /// How the client wants to be contacted.
    /// </summary>
    [JsonPropertyName("ContactMethod")]
    public required string ContactMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the person to be contacted by the assigned staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactName")]
    public string? ContactName { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the contact log is complete.
    /// When <c>false</c>, indicates the contact log isn’t complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsComplete")]
    public bool? IsComplete { get; init; }

    /// <summary>
    /// Any comments on the contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Comments")]
    public IReadOnlyList<string>? Comments { get; init; }

    /// <summary>
    /// The contact log types used to tag this contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Types")]
    public IReadOnlyList<AddContactLogType>? Types { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is a test request and no data is inserted into the subscriber’s database.&lt;br /&gt;
    /// When <c>false</c>, the database is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddContactLogRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && AssignedToStaffId.ValueEquals(other.AssignedToStaffId)
            && Text.ValueEquals(other.Text)
            && FollowupByDate.ValueEquals(other.FollowupByDate)
            && ContactMethod.ValueEquals(other.ContactMethod)
            && ContactName.ValueEquals(other.ContactName)
            && IsComplete.ValueEquals(other.IsComplete)
            && Comments.ValueEquals(other.Comments)
            && Types.ValueEquals(other.Types)
            && Test.ValueEquals(other.Test)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(AssignedToStaffId);
        hash.AddValue(Text);
        hash.AddValue(FollowupByDate);
        hash.AddValue(ContactMethod);
        hash.AddValue(ContactName);
        hash.AddValue(IsComplete);
        hash.AddValue(Comments);
        hash.AddValue(Types);
        hash.AddValue(Test);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
