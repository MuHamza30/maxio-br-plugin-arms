namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetGiftCardBalance operation.
/// </summary>
public sealed record GetGiftCardBalanceRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The barcode ID of the gift card for which you want the balance.
    /// </summary>
    public string? BarcodeId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
