using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetClassSchedules operation.
/// </summary>
public sealed record GetClassSchedulesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The class schedule IDs.
    /// &lt;br /&gt;Default: <b>all</b>
    /// </summary>
    public IReadOnlyList<int>? RequestClassScheduleIds { get; init; }

    /// <summary>
    /// The end date of the range. Return any active enrollments that occur on or before this day.
    /// &lt;br /&gt;Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// The location IDs.
    /// &lt;br /&gt;Default: <b>all</b>
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// The program IDs.
    /// &lt;br /&gt;Default: <b>all</b>
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// The session type IDs.
    /// &lt;br /&gt;Default: <b>all</b>
    /// </summary>
    public IReadOnlyList<int>? RequestSessionTypeIds { get; init; }

    /// <summary>
    /// The staff IDs.
    /// &lt;br /&gt;Default: <b>all</b>
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// The start date of the range. Return any active enrollments that occur on or after this day.
    /// &lt;br /&gt;Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
