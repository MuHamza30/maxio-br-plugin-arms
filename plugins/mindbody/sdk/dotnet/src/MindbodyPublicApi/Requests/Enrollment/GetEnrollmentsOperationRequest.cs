using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.Enrollment;

/// <summary>
/// The inputs of the GetEnrollments operation.
/// </summary>
public sealed record GetEnrollmentsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// A list of the requested class schedule IDs. If omitted, all class schedule IDs return.
    /// </summary>
    public IReadOnlyList<int>? RequestClassScheduleIds { get; init; }

    /// <summary>
    /// The end of the date range. The response returns any active enrollments that occur on or before this day.&lt;br /&gt;
    /// Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// List of the IDs for the requested locations. If omitted, all location IDs return.
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// List of the IDs for the requested programs. If omitted, all program IDs return.
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// List of the IDs for the requested session types. If omitted, all session types IDs return.
    /// </summary>
    public IReadOnlyList<int>? RequestSessionTypeIds { get; init; }

    /// <summary>
    /// List of the IDs for the requested staff IDs. If omitted, all staff IDs return.
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// The start of the date range. The response returns any active enrollments that occur on or after this day.&lt;br /&gt;
    /// Default: <b>today’s date</b>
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
