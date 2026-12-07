using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClients operation.
/// </summary>
public sealed record GetClientsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The requested client IDs.
    /// Default: <b>all IDs</b> that the authenticated user’s access level allows.&lt;br /&gt;
    /// Note: You can fetch information for maximum 20 clients at once.
    /// </summary>
    public IReadOnlyList<string>? RequestClientIDs { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates the results to include active and inactive clients.&lt;br /&gt;
    /// When <c>false</c>, indicates that only those clients who are marked as active should be returned.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIncludeInactive { get; init; }

    /// <summary>
    /// When <c>true</c>, filters the results to include only those clients marked as prospects for the business.&lt;br /&gt;
    /// When <c>false</c>, indicates that only those clients who are not marked prospects should be returned.
    /// </summary>
    public bool? RequestIsProspect { get; init; }

    /// <summary>
    /// Filters the results to include only the clients that have been modified on or after this date.
    /// </summary>
    public DateTimeOffset? RequestLastModifiedDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Text to use in the search. Can include FirstName, LastName, and Email. Note that user credentials must be provided.
    /// </summary>
    public string? RequestSearchText { get; init; }

    /// <summary>
    /// Filters results to clients with these <c>UniqueIDs</c>. This parameter cannot be used with <c>ClientIDs</c> or <c>SearchText</c>.
    /// Default: <b>all UniqueIDs</b> that the authenticated user’s access level allows.
    /// </summary>
    public IReadOnlyList<long>? RequestUniqueIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
