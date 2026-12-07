using System;

namespace MindbodyPublicApi.Requests.Payroll;

/// <summary>
/// The inputs of the GetScheduledServiceEarnings operation.
/// </summary>
public sealed record GetScheduledServiceEarningsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The end of the date range for the payroll information to be returned. The maximum allowed date range is 14 days.&lt;br /&gt;
    /// Default: <b>Today’s date</b>
    /// * If you do not supply an <c>EndDateTime</c>, the data returns for the period from the <c>StartDateTime</c> that you supply to today’s date.
    /// * If you do not supply an <c>EndDateTime</c> or a <c>StartDateTime</c>, data returns for the seven days prior to today’s date.
    /// </summary>
    public DateTimeOffset? RequestEndDateTime { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// A LocationId that you want to retrieve payroll information for. If you do not supply a <c>LocationId</c>, data from all locations is returned.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters the results to a single scheduled service. This parameter must be used with a single ScheduledServiceType.
    /// </summary>
    public long? RequestScheduledServiceId { get; init; }

    /// <summary>
    /// Filters the results to schedule service earnings for specific types of services. Possible values:
    /// * Class
    /// * Appointment
    /// </summary>
    public string? RequestScheduledServiceType { get; init; }

    /// <summary>
    /// A list of staff IDs that you want to retrieve payroll information for. If you do not supply a <c>StaffId</c>, all active staff members return, ordered by staff ID.
    /// </summary>
    public long? RequestStaffId { get; init; }

    /// <summary>
    /// The beginning of the date range for the payroll information to be returned. The maximum allowed date range is 14 days.
    /// * If you do not supply a <c>StartDateTime</c>, data returns for the seven days prior to the <c>EndDateTime</c> that you supply.
    /// * If you do not supply either a <c>StartDateTime</c> or an <c>EndDateTime</c>, the data returns for seven days prior to today’s date.
    /// </summary>
    public DateTimeOffset? RequestStartDateTime { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
