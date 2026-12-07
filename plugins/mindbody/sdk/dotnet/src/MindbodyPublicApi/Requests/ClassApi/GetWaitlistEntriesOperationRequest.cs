using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetWaitlistEntries operation.
/// </summary>
public sealed record GetWaitlistEntriesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The requested class IDs. If a class ID is present, the request automatically disregards any class schedule IDs in the request. &lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all ClassIds</b>
    /// </summary>
    public IReadOnlyList<int>? RequestClassIds { get; init; }

    /// <summary>
    /// The requested class schedule IDs. If a class ID is present, the request automatically disregards any class schedule IDs in the request.&lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all ClassScheduleIds</b>
    /// </summary>
    public IReadOnlyList<int>? RequestClassScheduleIds { get; init; }

    /// <summary>
    /// The requested client IDs.&lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all ClientIds</b>
    /// </summary>
    public IReadOnlyList<string>? RequestClientIds { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that past waiting list entries are hidden from clients.&lt;br /&gt;
    /// When <c>false</c>, indicates that past entries are not hidden from clients.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestHidePastEntries { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// The requested waiting list entry IDs.&lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all WaitlistEntryIds</b>
    /// </summary>
    public IReadOnlyList<int>? RequestWaitlistEntryIds { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
