namespace MindbodyPublicApi.Requests.PickASpot;

/// <summary>
/// The inputs of the DeleteReservation operation.
/// </summary>
public sealed record DeleteReservationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    public required string PathInfo { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
