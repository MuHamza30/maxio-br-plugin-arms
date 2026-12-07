using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SiteApi;

/// <summary>
/// The inputs of the GetMemberships operation.
/// </summary>
public sealed record GetMembershipsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The requested membership IDs.&lt;br /&gt;
    /// Default: <b>all</b> IDs that the authenticated user’s access level allows.
    /// </summary>
    public IReadOnlyList<int>? RequestMembershipIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
