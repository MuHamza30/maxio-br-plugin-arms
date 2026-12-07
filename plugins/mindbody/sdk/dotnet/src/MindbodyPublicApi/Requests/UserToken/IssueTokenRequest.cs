using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.UserToken;

/// <summary>
/// The inputs of the IssueToken operation.
/// </summary>
public sealed record IssueTokenRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    public required IssueRequest Body { get; init; }
}
