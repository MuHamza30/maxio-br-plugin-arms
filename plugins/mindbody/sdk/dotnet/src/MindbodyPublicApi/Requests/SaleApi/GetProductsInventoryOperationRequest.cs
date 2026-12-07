using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetProductsInventory operation.
/// </summary>
public sealed record GetProductsInventoryOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When included, the response only contains details about the specified Barcode Ids.
    /// </summary>
    public IReadOnlyList<string>? RequestBarcodeIds { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// When included, the response only contains details about the specified location Ids.
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// When included, the response only contains details about the specified product Ids.
    /// </summary>
    public IReadOnlyList<string>? RequestProductIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
