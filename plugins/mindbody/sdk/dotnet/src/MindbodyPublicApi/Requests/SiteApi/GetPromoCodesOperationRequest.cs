using System;

namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetPromoCodes operation.
/// </summary>
public sealed record GetPromoCodesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// If true, filters results to show only promocodes that are active. If <b>false</b>, all promocodes are returned.
    /// Default: <b>true</b>
    /// </summary>
    public bool? RequestActiveOnly { get; init; }

    /// <summary>
    /// Filters results to promocodes that were activated before this date.
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Filters results to promocodes that were modified on or after this date.
    /// </summary>
    public DateTimeOffset? RequestLastModifiedDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// If <c>true</c>, filters results to show only promocodes that can be used for online sale.
    /// If <c>false</c>, all promocodes are returned.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestOnlineOnly { get; init; }

    /// <summary>
    /// Filters results to promocodes that were activated after this date.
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
