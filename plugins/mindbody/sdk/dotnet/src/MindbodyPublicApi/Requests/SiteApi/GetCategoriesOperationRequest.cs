using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetCategories operation.
/// </summary>
public sealed record GetCategoriesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When <c>true</c>, the response only contains categories which are activated.
    /// When <c>false</c>, only deactivated categories are returned.
    /// Default: <b>All Categories</b>
    /// </summary>
    public bool? RequestActive { get; init; }

    /// <summary>
    /// When included, the response only contains details about the specified category Ids.
    /// </summary>
    public IReadOnlyList<int>? RequestCategoryIds { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// When <c>true</c>, the response only contains details about Revenue Categories.
    /// When <c>false</c>, only Product Revenue Categories are returned.
    /// Default: <b>All Categories</b>
    /// </summary>
    public bool? RequestService { get; init; }

    /// <summary>
    /// When included, the response only contains details about the specified subcategory Ids.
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
