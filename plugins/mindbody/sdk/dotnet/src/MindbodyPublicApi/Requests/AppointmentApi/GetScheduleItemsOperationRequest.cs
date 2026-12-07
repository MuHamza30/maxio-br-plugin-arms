using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the GetScheduleItems operation.
/// </summary>
public sealed record GetScheduleItemsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The end date of the requested date range.
    /// &lt;br /&gt;Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// When <c>true</c>, appointment preparation and finish unavailabilities are not returned.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    public bool? RequestIgnorePrepFinishTimes { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// A list of requested location IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// A list of requested staff IDs.
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// The start date of the requested date range.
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
