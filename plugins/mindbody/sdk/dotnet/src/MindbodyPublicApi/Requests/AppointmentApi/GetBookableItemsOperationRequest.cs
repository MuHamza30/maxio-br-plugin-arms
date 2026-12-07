using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the GetBookableItems operation.
/// </summary>
public sealed record GetBookableItemsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// A list of the requested session type IDs.
    /// </summary>
    public required IReadOnlyList<int> RequestSessionTypeIds { get; init; }

    /// <summary>
    /// If provided, filters out the appointment with this ID.
    /// </summary>
    public long? RequestAppointmentId { get; init; }

    /// <summary>
    /// The end date of the requested date range.
    /// &lt;br /&gt;Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// When <c>true</c>, availabilities that are non-default return, for example, a 30-minute availability with a 60-minute default session length.&lt;br /&gt;
    /// When <c>false</c>, only availabilities that have the default session length return.
    /// </summary>
    public bool? RequestIgnoreDefaultSessionLength { get; init; }

    /// <summary>
    /// When <c>true</c>, resource availabilities for the session type are returned.&lt;br /&gt;
    /// When <c>false</c>, resource availabilities are not returned default.
    /// </summary>
    public bool? RequestIncludeResourceAvailability { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// A list of the requested location IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// A list of the requested staff IDs. Omit parameter to return all staff availabilities.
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
