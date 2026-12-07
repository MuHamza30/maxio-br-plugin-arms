using System;
using System.Collections.Generic;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the GetActiveSessionTimes operation.
/// </summary>
public sealed record GetActiveSessionTimesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters results to times that end on or before this time on the current date. Any date provided is ignored..
    /// &lt;br /&gt;Default: <b>23:59:59</b>
    /// </summary>
    public DateTimeOffset? RequestEndTime { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters on the provided the schedule type. Either <c>SessionTypeIds</c> or <c>ScheduleType</c> must be provided.
    /// </summary>
    public RequestScheduleType? RequestScheduleType { get; init; }

    /// <summary>
    /// Filters on the provided session type IDs. Either <c>SessionTypeIds</c> or <c>ScheduleType</c> must be provided.
    /// </summary>
    public IReadOnlyList<int>? RequestSessionTypeIds { get; init; }

    /// <summary>
    /// Filters results to times that start on or after this time on the current date. Any date provided is ignored.
    /// &lt;br /&gt;Default: <b>00:00:00</b>
    /// </summary>
    public DateTimeOffset? RequestStartTime { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
