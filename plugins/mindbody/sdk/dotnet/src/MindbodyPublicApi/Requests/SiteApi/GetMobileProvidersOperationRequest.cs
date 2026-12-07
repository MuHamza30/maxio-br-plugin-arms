namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetMobileProviders operation.
/// </summary>
public sealed record GetMobileProvidersOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When <c>true</c>, the response only contains mobile providers which are activated.
    /// When <c>false</c>, only deactivated mobile providers are returned.
    /// Default: <b>All Mobile Providers</b>
    /// </summary>
    public bool? RequestActive { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
