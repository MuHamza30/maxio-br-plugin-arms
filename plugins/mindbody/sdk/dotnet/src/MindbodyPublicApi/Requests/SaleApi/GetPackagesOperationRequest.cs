using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetPackages operation.
/// </summary>
public sealed record GetPackagesOperationRequest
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
    /// The location ID to use to determine the tax for the products that this request returns.&lt;br /&gt;
    /// Default: <b>online store</b>
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// A list of the packages IDs to filter by.
    /// </summary>
    public IReadOnlyList<int>? RequestPackageIds { get; init; }

    /// <summary>
    /// When <c>true</c>, only returns products that can be sold online.&lt;br /&gt;
    /// When <c>false</c>, all products are returned.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestSellOnline { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
