using System;
using System.Collections.Generic;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetResourceAvailabilities operation.
/// </summary>
public sealed record GetResourceAvailabilitiesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// End date. If default, StartDate is used.
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Filter by location ids (optional)
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filter by program ids (optional)
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// Filter on resourceIds
    /// </summary>
    public IReadOnlyList<int>? RequestResourceIds { get; init; }

    /// <summary>
    /// Filter by schedule types (optional)
    /// </summary>
    public IReadOnlyList<RequestScheduleType>? RequestScheduleTypes { get; init; }

    /// <summary>
    /// Start time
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
