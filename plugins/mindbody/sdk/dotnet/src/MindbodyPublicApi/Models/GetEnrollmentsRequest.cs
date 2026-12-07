using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetEnrollmentsRequest
{
    /// <summary>
    /// A list of the requested class schedule IDs. If omitted, all class schedule IDs return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleIds")]
    public IReadOnlyList<int>? ClassScheduleIds { get; init; }

    /// <summary>
    /// The end of the date range. The response returns any active enrollments that occur on or before this day.&lt;br /&gt;
    /// Default: <b>StartDate</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// List of the IDs for the requested locations. If omitted, all location IDs return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIds")]
    public IReadOnlyList<int>? LocationIds { get; init; }

    /// <summary>
    /// List of the IDs for the requested programs. If omitted, all program IDs return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// List of the IDs for the requested session types. If omitted, all session types IDs return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeIds")]
    public IReadOnlyList<int>? SessionTypeIds { get; init; }

    /// <summary>
    /// List of the IDs for the requested staff IDs. If omitted, all staff IDs return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIds")]
    public IReadOnlyList<long>? StaffIds { get; init; }

    /// <summary>
    /// The start of the date range. The response returns any active enrollments that occur on or after this day.&lt;br /&gt;
    /// Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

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

    public virtual bool Equals(GetEnrollmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassScheduleIds.ValueEquals(other.ClassScheduleIds)
            && EndDate.ValueEquals(other.EndDate)
            && LocationIds.ValueEquals(other.LocationIds)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && SessionTypeIds.ValueEquals(other.SessionTypeIds)
            && StaffIds.ValueEquals(other.StaffIds)
            && StartDate.ValueEquals(other.StartDate)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassScheduleIds);
        hash.AddValue(EndDate);
        hash.AddValue(LocationIds);
        hash.AddValue(ProgramIds);
        hash.AddValue(SessionTypeIds);
        hash.AddValue(StaffIds);
        hash.AddValue(StartDate);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
