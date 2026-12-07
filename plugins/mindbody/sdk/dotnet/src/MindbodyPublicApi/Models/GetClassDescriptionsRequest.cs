using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetClassDescriptionsRequest
{
    /// <summary>
    /// The ID of the requested client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDescriptionId")]
    public int? ClassDescriptionId { get; init; }

    /// <summary>
    /// A list of requested program IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// Filters the results to class descriptions for scheduled classes that happen on or after the given date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartClassDateTime")]
    public DateTimeOffset? StartClassDateTime { get; init; }

    /// <summary>
    /// Filters the results to class descriptions for scheduled classes that happen before the given date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndClassDateTime")]
    public DateTimeOffset? EndClassDateTime { get; init; }

    /// <summary>
    /// Filters results to class descriptions for scheduled classes taught by the given staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// Filters results to classes descriptions for schedule classes as the given location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Includes inactive class descriptions, defaulting to true. When set to false, it filters out inactive class descriptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeInactive")]
    public bool? IncludeInactive { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetClassDescriptionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassDescriptionId.ValueEquals(other.ClassDescriptionId)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && StartClassDateTime.ValueEquals(other.StartClassDateTime)
            && EndClassDateTime.ValueEquals(other.EndClassDateTime)
            && StaffId.ValueEquals(other.StaffId)
            && LocationId.ValueEquals(other.LocationId)
            && IncludeInactive.ValueEquals(other.IncludeInactive)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassDescriptionId);
        hash.AddValue(ProgramIds);
        hash.AddValue(StartClassDateTime);
        hash.AddValue(EndClassDateTime);
        hash.AddValue(StaffId);
        hash.AddValue(LocationId);
        hash.AddValue(IncludeInactive);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
