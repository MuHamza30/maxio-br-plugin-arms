using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetGiftCards operation.
/// </summary>
public sealed record GetGiftCardsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters the results to the requested gift card IDs.&lt;br /&gt;
    /// Default: <b>all</b> gift cards.
    /// </summary>
    public IReadOnlyList<int>? RequestIds { get; init; }

    /// <summary>
    /// When <c>true</c>, includes custom gift card layouts.&lt;br /&gt;
    /// When <c>false</c>, includes only system layouts.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIncludeCustomLayouts { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// When included, returns gift cards that are sold at the provided location ID.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// When <c>true</c>, only returns gift cards that are sold online.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestSoldOnline { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
