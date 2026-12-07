using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetClassDescriptions operation.
/// </summary>
public sealed record GetClassDescriptionsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the requested client.
    /// </summary>
    public int? RequestClassDescriptionId { get; init; }

    /// <summary>
    /// Filters the results to class descriptions for scheduled classes that happen before the given date and time.
    /// </summary>
    public DateTimeOffset? RequestEndClassDateTime { get; init; }

    /// <summary>
    /// Includes inactive class descriptions, defaulting to true. When set to false, it filters out inactive class descriptions.
    /// </summary>
    public bool? RequestIncludeInactive { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Filters results to classes descriptions for schedule classes as the given location.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// A list of requested program IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// Filters results to class descriptions for scheduled classes taught by the given staff member.
    /// </summary>
    public long? RequestStaffId { get; init; }

    /// <summary>
    /// Filters the results to class descriptions for scheduled classes that happen on or after the given date and time.
    /// </summary>
    public DateTimeOffset? RequestStartClassDateTime { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
