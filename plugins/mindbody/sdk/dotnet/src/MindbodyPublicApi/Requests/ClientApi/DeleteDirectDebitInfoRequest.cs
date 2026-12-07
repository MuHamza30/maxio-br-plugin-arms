namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the DeleteDirectDebitInfo operation.
/// </summary>
public sealed record DeleteDirectDebitInfoRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the client.
    /// </summary>
    public string? ClientId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
