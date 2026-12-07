using System;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientSchedule operation.
/// </summary>
public sealed record GetClientScheduleOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The number of sites to skip when returning the site associated with a client.
    /// </summary>
    public int? RequestClientAssociatedSitesOffset { get; init; }

    /// <summary>
    /// The ID of the requested client.
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that past and scheduled client visits across all sites in the region are returned.
    /// When <c>false</c>, indicates that only visits at the current site are returned.
    /// </summary>
    public bool? RequestCrossRegionalLookup { get; init; }

    /// <summary>
    /// The date past which class visits are not returned.
    /// Default is today’s date
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// When <c>true</c>, waitlist entries are included in the response.
    /// When <c>false</c>, waitlist entries are removed from the response.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIncludeWaitlistEntries { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// The date before which class visits are not returned.
    /// Default is the end date
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// The unique ID of the requested client.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    public long? RequestUniqueClientId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
