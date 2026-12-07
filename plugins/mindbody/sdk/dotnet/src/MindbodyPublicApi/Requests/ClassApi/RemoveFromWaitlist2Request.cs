using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the RemoveFromWaitlist2 operation.
/// </summary>
public sealed record RemoveFromWaitlist2Request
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
