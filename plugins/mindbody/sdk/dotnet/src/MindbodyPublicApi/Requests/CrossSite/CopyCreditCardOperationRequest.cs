using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.CrossSite;

/// <summary>
/// The inputs of the CopyCreditCard operation.
/// </summary>
public sealed record CopyCreditCardOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";

    public required CopyCreditCardRequest Body { get; init; }
}
