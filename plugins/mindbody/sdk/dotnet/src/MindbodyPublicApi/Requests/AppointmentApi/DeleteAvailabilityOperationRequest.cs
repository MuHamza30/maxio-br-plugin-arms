namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the DeleteAvailability operation.
/// </summary>
public sealed record DeleteAvailabilityOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the availability or unavailability.
    /// </summary>
    public int? DeleteAvailabilityRequestAvailabilityId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is a test request and no data is deleted from the subscriber’s database.
    /// When <c>false</c>, the record will be deleted.
    /// Default: <b>false</b>
    /// </summary>
    public bool? DeleteAvailabilityRequestTest { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
