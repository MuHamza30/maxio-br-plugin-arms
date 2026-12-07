using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetProducts operation.
/// </summary>
public sealed record GetProductsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// A list of revenue category IDs to filter by. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    public IReadOnlyList<int>? RequestCategoryIds { get; init; }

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
    /// The barcode number of the product to be filter by.
    /// </summary>
    public IReadOnlyList<string>? RequestProductIds { get; init; }

    /// <summary>
    /// A search filter, used for searching by term.
    /// </summary>
    public string? RequestSearchText { get; init; }

    /// <summary>
    /// A list of secondary categories to filter by. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    public IReadOnlyList<int>? RequestSecondaryCategoryIds { get; init; }

    /// <summary>
    /// When <c>true</c>, only products that can be sold online are returned.&lt;br /&gt;
    /// When <c>false</c>, all products are returned.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestSellOnline { get; init; }

    /// <summary>
    /// A list of subcategory IDs to filter by. Use this ID when calling the GET Categories endpoint.
    /// </summary>
    public IReadOnlyList<int>? RequestSubCategoryIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
