using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetContracts operation.
/// </summary>
public sealed record GetContractsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the location that has the requested contracts and AutoPay options.
    /// </summary>
    public required int RequestLocationId { get; init; }

    /// <summary>
    /// When included, the response only contains details about the specified contract IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestContractIds { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// PromoCode to apply
    /// </summary>
    public string? RequestPromoCode { get; init; }

    /// <summary>
    /// When <c>true</c>, the response only contains details about contracts and AutoPay options that can be sold online.
    ///  When <c>false</c>, all contracts are returned.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestSoldOnline { get; init; }

    /// <summary>
    /// The ID of the client.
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
