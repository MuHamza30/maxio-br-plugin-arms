using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetClasses operation.
/// </summary>
public sealed record GetClassesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The requested class description IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestClassDescriptionIds { get; init; }

    /// <summary>
    /// The requested class IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestClassIds { get; init; }

    /// <summary>
    /// The requested classSchedule Ids.
    /// </summary>
    public IReadOnlyList<int>? RequestClassScheduleIds { get; init; }

    /// <summary>
    /// The client ID of the client who is viewing this class list. Based on identity, the client may be able to see additional information, such as membership specials.
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// The requested end date for filtering.
    /// NOTE: ClassDate does not take Class Time into consideration.
    /// &lt;br /&gt;Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestEndDateTime { get; init; }

    /// <summary>
    /// When <c>true</c>, canceled classes are removed from the response.&lt;br /&gt;
    /// When <c>false</c>, canceled classes are included in the response.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestHideCanceledClasses { get; init; }

    /// <summary>
    /// When included in the request, only records modified on or after the <c>LastModifiedDate</c> specified are included in the response.
    /// </summary>
    public DateTimeOffset? RequestLastModifiedDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// A list of location IDs on which to base the search.
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// A list of program IDs on which to base the search.
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// When <c>true</c>, classes outside scheduling window are removed from the response.&lt;br /&gt;
    /// When <c>false</c>, classes are included in the response, regardless of the scheduling window.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestSchedulingWindow { get; init; }

    /// <summary>
    /// A list of semester IDs on which to base the search.
    /// </summary>
    public IReadOnlyList<int>? RequestSemesterIds { get; init; }

    /// <summary>
    /// A list of session type IDs on which to base the search.
    /// </summary>
    public IReadOnlyList<int>? RequestSessionTypeIds { get; init; }

    /// <summary>
    /// The requested IDs of the teaching staff members.
    /// </summary>
    public IReadOnlyList<long>? RequestStaffIds { get; init; }

    /// <summary>
    /// The requested start date for filtering. This also determines what you will see for the ‘BookingWindow’ StartDateTime in the response. For example, if you pass a StartDateTime that is on OR before the BookingWindow ‘Open’ days of the class, you will retrieve the actual ‘StartDateTime’ for the Booking Window. If you pass a StartDateTime that is after the BookingWindow ‘date’, then you will receive results based on that start date.
    /// NOTE: ClassDate does not take Class Time into consideration.
    /// </summary>
    public DateTimeOffset? RequestStartDateTime { get; init; }

    /// <summary>
    /// The unique ID of the client who is viewing this class list. Based on identity, the client may be able to see additional information, such as membership specials.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    public long? RequestUniqueClientId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
