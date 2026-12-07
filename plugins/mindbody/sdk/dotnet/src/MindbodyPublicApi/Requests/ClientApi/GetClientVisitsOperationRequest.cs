using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientVisits operation.
/// </summary>
public sealed record GetClientVisitsOperationRequest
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
    /// When <c>true</c>, indicates that past and scheduled client visits across all sites in the region are returned.&lt;br /&gt;
    /// When <c>false</c>, indicates that only visits at the current site are returned.
    /// </summary>
    public bool? RequestCrossRegionalLookup { get; init; }

    /// <summary>
    /// The date past which class visits are not returned.
    /// Default: <b>today's date</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// A list of TypeTaken description values (case-insensitive) to exclude from the results.&lt;br /&gt;
    /// Visits whose TypeTaken matches any value in this list are omitted.&lt;br /&gt;
    /// When empty or not provided, no visits are excluded by TypeTaken.&lt;br /&gt;
    /// </summary>
    public IReadOnlyList<string>? RequestExcludeTypeTakenDescriptions { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// The sort order for the results.&lt;br /&gt;
    /// When <c>desc</c>, results are returned in descending order (newest first).&lt;br /&gt;
    /// When <c>asc</c>, results are returned in ascending order (oldest first).
    /// </summary>
    public string? RequestOrder { get; init; }

    /// <summary>
    /// The date before which class visits are not returned.
    /// Default: <b>the end date</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// The unique ID of the requested client.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    public long? RequestUniqueClientId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that only visits that have not been paid for are returned.&lt;br /&gt;
    /// When <c>false</c>, indicates that all visits are returned, regardless of whether they have been paid for.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestUnpaidsOnly { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
