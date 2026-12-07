using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientAccountBalances operation.
/// </summary>
public sealed record GetClientAccountBalancesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The list of clients IDs for which you want account balances.
    /// </summary>
    public required IReadOnlyList<string> RequestClientIds { get; init; }

    /// <summary>
    /// The date you want a balance relative to.
    /// Default: <b>the current date</b>
    /// </summary>
    public DateTimeOffset? RequestBalanceDate { get; init; }

    /// <summary>
    /// The class ID of the event for which you want a balance.
    /// </summary>
    public int? RequestClassId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
