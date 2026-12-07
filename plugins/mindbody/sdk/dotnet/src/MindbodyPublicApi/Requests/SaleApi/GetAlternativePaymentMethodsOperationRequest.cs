namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetAlternativePaymentMethods operation.
/// </summary>
public sealed record GetAlternativePaymentMethodsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The client ID
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// The location ID
    /// Default: <b>null</b> (Online store location)
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
