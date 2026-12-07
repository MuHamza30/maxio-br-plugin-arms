namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the DeleteClientFormulaNote operation.
/// </summary>
public sealed record DeleteClientFormulaNoteOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The client ID of the client whose formula note needs to be deleted.
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// The formula note ID for the note to be deleted.
    /// </summary>
    public required long RequestFormulaNoteId { get; init; }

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
