using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.StaffApi;

/// <summary>
/// The inputs of the GetSalesReps operation.
/// </summary>
public sealed record GetSalesRepsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When <c>true</c>, will return only active reps data.
    /// Default : <b>false</b>
    /// </summary>
    public bool? RequestActiveOnly { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// This is the list of the sales rep numbers for which the salesrep data will be fetched.
    /// </summary>
    public IReadOnlyList<int>? RequestSalesRepNumbers { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
