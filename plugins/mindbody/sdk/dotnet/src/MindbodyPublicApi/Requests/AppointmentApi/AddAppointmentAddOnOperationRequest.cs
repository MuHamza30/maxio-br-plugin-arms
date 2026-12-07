using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the AddAppointmentAddOn operation.
/// </summary>
public sealed record AddAppointmentAddOnOperationRequest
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

    public required AddAppointmentAddOnRequest Body { get; init; }
}
