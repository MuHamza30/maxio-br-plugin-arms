using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A contact log.
/// </summary>
public record ContactLog
{
    /// <summary>
    /// The contact log’s ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The contact log’s body text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Text")]
    public string? Text { get; init; }

    /// <summary>
    /// The local date and time when the contact log was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDateTime")]
    public DateTimeOffset? CreatedDateTime { get; init; }

    /// <summary>
    /// The date by which the assigned staff member should close or follow up on this contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FollowupByDate")]
    public DateTimeOffset? FollowupByDate { get; init; }

    /// <summary>
    /// The method by which the client wants to be contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactMethod")]
    public string? ContactMethod { get; init; }

    /// <summary>
    /// The name of the client to contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactName")]
    public string? ContactName { get; init; }

    /// <summary>
    /// The Client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Client")]
    public Client? Client { get; init; }

    /// <summary>
    /// The Staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public Staff? CreatedBy { get; init; }

    /// <summary>
    /// The Staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedTo")]
    public Staff? AssignedTo { get; init; }

    /// <summary>
    /// Information about the comment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Comments")]
    public IReadOnlyList<ContactLogComment>? Comments { get; init; }

    /// <summary>
    /// Information about the type of contact log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Types")]
    public IReadOnlyList<ContactLogType>? Types { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactLog? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Text.ValueEquals(other.Text)
            && CreatedDateTime.ValueEquals(other.CreatedDateTime)
            && FollowupByDate.ValueEquals(other.FollowupByDate)
            && ContactMethod.ValueEquals(other.ContactMethod)
            && ContactName.ValueEquals(other.ContactName)
            && Client.ValueEquals(other.Client)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && AssignedTo.ValueEquals(other.AssignedTo)
            && Comments.ValueEquals(other.Comments)
            && Types.ValueEquals(other.Types)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Text);
        hash.AddValue(CreatedDateTime);
        hash.AddValue(FollowupByDate);
        hash.AddValue(ContactMethod);
        hash.AddValue(ContactName);
        hash.AddValue(Client);
        hash.AddValue(CreatedBy);
        hash.AddValue(AssignedTo);
        hash.AddValue(Comments);
        hash.AddValue(Types);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
