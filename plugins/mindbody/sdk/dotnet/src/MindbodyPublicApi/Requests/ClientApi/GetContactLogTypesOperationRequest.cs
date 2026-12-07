namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetContactLogTypes operation.
/// </summary>
public sealed record GetContactLogTypesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The requested ContactLogType ID.
    /// Default: <b>all</b> IDs that the authenticated user’s access level allows.
    /// </summary>
    public int? RequestContactLogTypeId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
