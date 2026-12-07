using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetCourses operation.
/// </summary>
public sealed record GetCoursesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Return only courses that are available for the specified CourseIds.
    /// </summary>
    public IReadOnlyList<long>? GetCoursesRequestCourseIDs { get; init; }

    /// <summary>
    /// The end date range. Any active courses that are on or before this day.
    /// &lt;br /&gt;(optional) Defaults to StartDate.
    /// </summary>
    public DateTimeOffset? GetCoursesRequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? GetCoursesRequestLimit { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified LocationIds.
    /// </summary>
    public IReadOnlyList<int>? GetCoursesRequestLocationIDs { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? GetCoursesRequestOffset { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified ProgramIds.
    /// </summary>
    public IReadOnlyList<int>? GetCoursesRequestProgramIDs { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified SemesterIds.
    /// </summary>
    public IReadOnlyList<int>? GetCoursesRequestSemesterIDs { get; init; }

    /// <summary>
    /// Return only courses that are available for the specified StaffIds.
    /// </summary>
    public IReadOnlyList<long>? GetCoursesRequestStaffIDs { get; init; }

    /// <summary>
    /// The start date range. Any active courses that are on or after this day.
    /// &lt;br /&gt;(optional) Defaults to today.
    /// </summary>
    public DateTimeOffset? GetCoursesRequestStartDate { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
