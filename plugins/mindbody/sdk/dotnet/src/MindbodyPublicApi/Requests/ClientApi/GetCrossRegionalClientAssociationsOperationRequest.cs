namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetCrossRegionalClientAssociations operation.
/// </summary>
public sealed record GetCrossRegionalClientAssociationsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Looks up the cross regional associations by the client’s ID.
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// Looks up the cross regional associations by the client’s email address.
    /// </summary>
    public string? RequestEmail { get; init; }

    /// <summary>
    /// Used to exclude inactive and deleted sites from the results.
    /// When this flag is set to <c>true</c>, client profiles associated with inactive and deleted sites are not getting returned.
    /// When this flag is set to <c>false</c>,client profiles associated with inactive and deleted sites are getting returned.
    /// Default: <b>true</b>
    /// </summary>
    public bool? RequestExcludeInactiveSites { get; init; }

    /// <summary>
    /// First name (used for email queries)
    /// </summary>
    public string? RequestFirstName { get; init; }

    /// <summary>
    /// Last name (used for email queries)
    /// </summary>
    public string? RequestLastName { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Looks up the cross regional associations by the unique client’s ID.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId' OR the 'Email'.
    /// 'UniqueClientId' takes precedence when provided. If not, but both 'ClientId' and 'Email' are provided, 'ClientId' is used by default.
    /// </summary>
    public long? RequestUniqueClientId { get; init; }

    /// <summary>
    /// Use newer method
    /// </summary>
    public bool? RequestV2 { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
