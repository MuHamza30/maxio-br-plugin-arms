namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientContracts operation.
/// </summary>
public sealed record GetClientContractsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the client (RssId).
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// Determines how many sites are skipped over when retrieving a client’s cross regional contracts. Used when a client ID is linked to more than ten sites in an organization. Only a maximum of ten site databases are queried when this call is made and <c>CrossRegionalLookup</c> is set to <c>true</c>. To change which sites are queried, change this offset value.
    /// Default: <b>0</b>
    /// </summary>
    public int? RequestClientAssociatedSitesOffset { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the requesting client’s cross regional contracts are returned, if any.&lt;br /&gt;
    /// When <c>false</c>, indicates that cross regional contracts are not returned.
    /// </summary>
    public bool? RequestCrossRegionalLookup { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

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
