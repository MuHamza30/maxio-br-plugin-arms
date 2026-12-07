using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetStaffRequest
{
    /// <summary>
    /// A list of the requested staff IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIds")]
    public IReadOnlyList<long>? StaffIds { get; init; }

    /// <summary>
    /// Filters to apply to the search. Possible values are:
    /// * StaffViewable
    /// * AppointmentInstructor
    /// * ClassInstructor
    /// * Male
    /// * Female
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<string>? Filters { get; init; }

    /// <summary>
    /// Return only staff members that are available for the specified session type. You must supply a valid <c>StartDateTime</c> and <c>LocationID</c> to use this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// Return only staff members that are available at the specified date and time. You must supply a valid <c>SessionTypeID</c> and <c>LocationID</c> to use this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Return only staff members that are available at the specified location. You must supply a valid <c>SessionTypeID</c> and <c>StartDateTime</c> to use this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that results include active and inactive staff members.&lt;br /&gt;
    /// When <c>false</c>, indicates that only active staff members should be returned.
    /// Default: <b>false</b>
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

    public virtual bool Equals(GetStaffRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StaffIds.ValueEquals(other.StaffIds)
            && Filters.ValueEquals(other.Filters)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && StartDateTime.ValueEquals(other.StartDateTime)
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
        hash.AddValue(StaffIds);
        hash.AddValue(Filters);
        hash.AddValue(SessionTypeId);
        hash.AddValue(StartDateTime);
        hash.AddValue(LocationId);
        hash.AddValue(IncludeInactive);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
