using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetClassesRequest
{
    /// <summary>
    /// The requested class description IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassDescriptionIds")]
    public IReadOnlyList<int>? ClassDescriptionIds { get; init; }

    /// <summary>
    /// The requested class IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassIds")]
    public IReadOnlyList<int>? ClassIds { get; init; }

    /// <summary>
    /// The requested classSchedule Ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleIds")]
    public IReadOnlyList<int>? ClassScheduleIds { get; init; }

    /// <summary>
    /// The requested IDs of the teaching staff members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIds")]
    public IReadOnlyList<long>? StaffIds { get; init; }

    /// <summary>
    /// The requested start date for filtering. This also determines what you will see for the ‘BookingWindow’ StartDateTime in the response. For example, if you pass a StartDateTime that is on OR before the BookingWindow ‘Open’ days of the class, you will retrieve the actual ‘StartDateTime’ for the Booking Window. If you pass a StartDateTime that is after the BookingWindow ‘date’, then you will receive results based on that start date.
    /// NOTE: ClassDate does not take Class Time into consideration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The requested end date for filtering.
    /// NOTE: ClassDate does not take Class Time into consideration.
    /// &lt;br /&gt;Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The client ID of the client who is viewing this class list. Based on identity, the client may be able to see additional information, such as membership specials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The unique ID of the client who is viewing this class list. Based on identity, the client may be able to see additional information, such as membership specials.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// A list of program IDs on which to base the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// A list of session type IDs on which to base the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeIds")]
    public IReadOnlyList<int>? SessionTypeIds { get; init; }

    /// <summary>
    /// A list of location IDs on which to base the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIds")]
    public IReadOnlyList<int>? LocationIds { get; init; }

    /// <summary>
    /// A list of semester IDs on which to base the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SemesterIds")]
    public IReadOnlyList<int>? SemesterIds { get; init; }

    /// <summary>
    /// When <c>true</c>, canceled classes are removed from the response.&lt;br /&gt;
    /// When <c>false</c>, canceled classes are included in the response.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HideCanceledClasses")]
    public bool? HideCanceledClasses { get; init; }

    /// <summary>
    /// When <c>true</c>, classes outside scheduling window are removed from the response.&lt;br /&gt;
    /// When <c>false</c>, classes are included in the response, regardless of the scheduling window.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchedulingWindow")]
    public bool? SchedulingWindow { get; init; }

    /// <summary>
    /// When included in the request, only records modified on or after the <c>LastModifiedDate</c> specified are included in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetClassesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassDescriptionIds.ValueEquals(other.ClassDescriptionIds)
            && ClassIds.ValueEquals(other.ClassIds)
            && ClassScheduleIds.ValueEquals(other.ClassScheduleIds)
            && StaffIds.ValueEquals(other.StaffIds)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && ClientId.ValueEquals(other.ClientId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && SessionTypeIds.ValueEquals(other.SessionTypeIds)
            && LocationIds.ValueEquals(other.LocationIds)
            && SemesterIds.ValueEquals(other.SemesterIds)
            && HideCanceledClasses.ValueEquals(other.HideCanceledClasses)
            && SchedulingWindow.ValueEquals(other.SchedulingWindow)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassDescriptionIds);
        hash.AddValue(ClassIds);
        hash.AddValue(ClassScheduleIds);
        hash.AddValue(StaffIds);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(ClientId);
        hash.AddValue(UniqueClientId);
        hash.AddValue(ProgramIds);
        hash.AddValue(SessionTypeIds);
        hash.AddValue(LocationIds);
        hash.AddValue(SemesterIds);
        hash.AddValue(HideCanceledClasses);
        hash.AddValue(SchedulingWindow);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
