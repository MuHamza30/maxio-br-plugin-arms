using System;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the GetAvailableDates operation.
/// </summary>
public sealed record GetAvailableDatesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// required requested session type ID.
    /// </summary>
    public required int RequestSessionTypeId { get; init; }

    /// <summary>
    /// The end date of the requested date range.
    /// &lt;br /&gt;Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// optional requested location ID.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// optional requested staff ID.
    /// </summary>
    public long? RequestStaffId { get; init; }

    /// <summary>
    /// The start date of the requested date range. If omitted, the default is used.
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
