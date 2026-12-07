using System.Collections.Generic;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetPrograms operation.
/// </summary>
public sealed record GetProgramsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// If <c>true</c>, filters results to show only those programs that are shown online.&lt;br /&gt;
    /// If <c>false</c>, all programs are returned.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestOnlineOnly { get; init; }

    /// <summary>
    /// Program Ids to filter for
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// A schedule type used to filter the returned results. Possible values are:
    /// * All
    /// * Class
    /// * Enrollment
    /// * Appointment
    /// * Resource
    /// * Media
    /// * Arrival
    /// </summary>
    public RequestScheduleType? RequestScheduleType { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
