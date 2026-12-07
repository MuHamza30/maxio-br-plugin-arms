using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the GetStaffAppointments operation.
/// </summary>
public sealed record GetStaffAppointmentsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// A list of the requested appointment IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestAppointmentIds { get; init; }

    /// <summary>
    /// The client ID to be returned.
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// The end date of the requested date range.
    /// &lt;br /&gt;Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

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
    /// List of staff IDs to be returned. Omit parameter to return staff appointments for all staff.
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// The start date of the requested date range. If omitted, the default is used.
    /// &lt;br /&gt;Default: <b>today's date</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// When <c>true</c>, the staff DisplayName will be populated based on site-level settings.
    /// When <c>false</c> or omitted, the staff DisplayName will contain only the FirstName.
    /// </summary>
    public bool? RequestUseSiteSettingsStaffName { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
