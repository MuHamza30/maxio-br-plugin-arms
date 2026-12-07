using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.StaffApi;

/// <summary>
/// The inputs of the GetStaff operation.
/// </summary>
public sealed record GetStaffOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters to apply to the search. Possible values are:
    /// * StaffViewable
    /// * AppointmentInstructor
    /// * ClassInstructor
    /// * Male
    /// * Female
    /// </summary>
    public IReadOnlyList<string>? RequestFilters { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that results include active and inactive staff members.&lt;br /&gt;
    /// When <c>false</c>, indicates that only active staff members should be returned.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIncludeInactive { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Return only staff members that are available at the specified location. You must supply a valid <c>SessionTypeID</c> and <c>StartDateTime</c> to use this parameter.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Return only staff members that are available for the specified session type. You must supply a valid <c>StartDateTime</c> and <c>LocationID</c> to use this parameter.
    /// </summary>
    public int? RequestSessionTypeId { get; init; }

    /// <summary>
    /// A list of the requested staff IDs.
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// Return only staff members that are available at the specified date and time. You must supply a valid <c>SessionTypeID</c> and <c>LocationID</c> to use this parameter.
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
