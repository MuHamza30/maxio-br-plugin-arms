using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.AppointmentApi;

/// <summary>
/// The inputs of the RemoveFromWaitlist operation.
/// </summary>
public sealed record RemoveFromWaitlistOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// A list of <c>WaitlistEntryIds</c> to remove from the waiting list.
    /// </summary>
    public required IReadOnlyList<int> RequestWaitlistEntryIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
