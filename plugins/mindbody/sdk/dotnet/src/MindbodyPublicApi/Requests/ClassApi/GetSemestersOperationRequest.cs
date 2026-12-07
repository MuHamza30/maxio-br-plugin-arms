using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetSemesters operation.
/// </summary>
public sealed record GetSemestersOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When true, the response only contains semesters which are activated. When false, only deactivated semesters are returned.
    /// Default: <b>All semesters</b>
    /// </summary>
    public bool? RequestActive { get; init; }

    /// <summary>
    /// The end date for the range. All semesters that are on or before this day.
    /// Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// The requested semester IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestSemesterIDs { get; init; }

    /// <summary>
    /// The start date for the range. All semesters that are on or after this day.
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
