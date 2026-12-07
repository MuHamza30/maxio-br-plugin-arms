using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// This is the request class for the get courses API
/// </summary>
public record GetCoursesRequest
{
    /// <summary>
    /// Return only courses that are available for the specified LocationIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIDs")]
    public IReadOnlyList<int>? LocationIDs { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified CourseIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CourseIDs")]
    public IReadOnlyList<long>? CourseIDs { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified StaffIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIDs")]
    public IReadOnlyList<long>? StaffIDs { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified ProgramIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIDs")]
    public IReadOnlyList<int>? ProgramIDs { get; init; }

    /// <summary>
    /// The start date range. Any active courses that are on or after this day.
    /// &lt;br /&gt;(optional) Defaults to today.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The end date range. Any active courses that are on or before this day.
    /// &lt;br /&gt;(optional) Defaults to StartDate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified SemesterIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SemesterIDs")]
    public IReadOnlyList<int>? SemesterIDs { get; init; }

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

    public virtual bool Equals(GetCoursesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationIDs.ValueEquals(other.LocationIDs)
            && CourseIDs.ValueEquals(other.CourseIDs)
            && StaffIDs.ValueEquals(other.StaffIDs)
            && ProgramIDs.ValueEquals(other.ProgramIDs)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && SemesterIDs.ValueEquals(other.SemesterIDs)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationIDs);
        hash.AddValue(CourseIDs);
        hash.AddValue(StaffIDs);
        hash.AddValue(ProgramIDs);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(SemesterIDs);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
