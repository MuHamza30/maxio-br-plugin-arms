using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetContactLogs operation.
/// </summary>
public sealed record GetContactLogsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the client whose contact logs are being requested.
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// Filters the results to contact logs created before this date.&lt;br /&gt;
    /// Default: <b>the start date</b>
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
    /// When <c>true</c>, system-generated contact logs are returned in the results.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestShowSystemGenerated { get; init; }

    /// <summary>
    /// Filters the results to return contact logs assigned to one or more staff IDs.
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// Filters the results to contact logs created on or after this date.&lt;br /&gt;
    /// Default: <b>the current date</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// Filters the results to contact logs assigned one or more of these subtype IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestSubtypeIds { get; init; }

    /// <summary>
    /// Filters the results to contact logs assigned one or more of these type IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestTypeIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
