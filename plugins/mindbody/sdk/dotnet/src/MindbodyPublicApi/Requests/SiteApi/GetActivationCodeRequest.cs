namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetActivationCode operation.
/// </summary>
public sealed record GetActivationCodeRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
