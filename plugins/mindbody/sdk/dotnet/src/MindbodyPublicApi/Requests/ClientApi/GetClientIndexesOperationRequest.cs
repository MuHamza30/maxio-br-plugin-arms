namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientIndexes operation.
/// </summary>
public sealed record GetClientIndexesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When <c>true</c>, filters the results to only indexes that are required on creation.&lt;br /&gt;
    /// When <c>false</c> or omitted, returns all of the client indexes.
    /// </summary>
    public bool? RequestRequiredOnly { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
