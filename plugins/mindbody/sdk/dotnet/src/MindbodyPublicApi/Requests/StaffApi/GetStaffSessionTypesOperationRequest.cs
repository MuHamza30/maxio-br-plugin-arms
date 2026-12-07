using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.StaffApi;

/// <summary>
/// The inputs of the GetStaffSessionTypes operation.
/// </summary>
public sealed record GetStaffSessionTypesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the staff member whose session types you want to return.
    /// </summary>
    public required long RequestStaffId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that only the session types that can be booked online should be returned.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestOnlineOnly { get; init; }

    /// <summary>
    /// Filters results to session types that belong to one of the given program IDs. If omitted, all program IDs return.
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
