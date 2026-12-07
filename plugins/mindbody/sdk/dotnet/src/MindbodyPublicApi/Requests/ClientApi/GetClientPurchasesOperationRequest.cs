using System;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientPurchases operation.
/// </summary>
public sealed record GetClientPurchasesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the client you are querying for purchases.
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// Filters results to purchases made before this timestamp.&lt;br /&gt;
    /// Default: <b>end of today</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters results to the single record associated with this ID.
    /// </summary>
    public int? RequestSaleId { get; init; }

    /// <summary>
    /// Filters results to purchases made on or after this timestamp.&lt;br /&gt;
    /// Default: <b>now</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// The unique ID of the requested client.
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
