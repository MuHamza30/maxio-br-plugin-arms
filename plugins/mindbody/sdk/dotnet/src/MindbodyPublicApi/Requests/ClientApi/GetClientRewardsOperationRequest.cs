using System;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientRewards operation.
/// </summary>
public sealed record GetClientRewardsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the client.
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// The end date of transaction.
    /// Default: <b>StartDate</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// The start date of transaction.
    /// Default: <b>today</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
