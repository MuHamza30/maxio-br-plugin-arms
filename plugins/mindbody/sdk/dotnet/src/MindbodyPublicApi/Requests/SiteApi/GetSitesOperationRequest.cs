using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetSites operation.
/// </summary>
public sealed record GetSitesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// This is an optional parameter to get lead channels for a Site.
    /// </summary>
    public bool? RequestIncludeLeadChannels { get; init; }

    /// <summary>
    /// Include whether or not studios have per staff pricing enabled.
    /// </summary>
    public bool? RequestIncludePerStaffPricing { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// List of the requested site IDs. When omitted, returns all sites that the source has access to.
    /// </summary>
    public IReadOnlyList<int>? RequestSiteIds { get; init; }

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
