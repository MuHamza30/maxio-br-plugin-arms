namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the DeleteAppointmentAddOn operation.
/// </summary>
public sealed record DeleteAppointmentAddOnRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    public required long Id { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
