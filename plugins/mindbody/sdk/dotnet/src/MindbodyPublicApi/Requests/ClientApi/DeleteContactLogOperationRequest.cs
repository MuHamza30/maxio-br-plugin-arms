namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the DeleteContactLog operation.
/// </summary>
public sealed record DeleteContactLogOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The client ID of the client whose Contact Log is being deleted.
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// The Contact Log ID.
    /// </summary>
    public required long RequestContactLogId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is a test request and no data is inserted into the subscriber’s database.
    /// When <c>false</c>, the database is updated.
    /// </summary>
    public bool? RequestTest { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
