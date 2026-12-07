namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientDuplicates operation.
/// </summary>
public sealed record GetClientDuplicatesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The client email to match on when searching for duplicates.
    /// </summary>
    public string? RequestEmail { get; init; }

    /// <summary>
    /// The client first name to match on when searching for duplicates.
    /// </summary>
    public string? RequestFirstName { get; init; }

    /// <summary>
    /// The client last name to match on when searching for duplicates.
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
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
