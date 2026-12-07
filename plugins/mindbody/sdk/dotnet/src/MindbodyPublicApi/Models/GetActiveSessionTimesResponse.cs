using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetActiveSessionTimesResponse
{
    /// <summary>
    /// Contains information about the pagination to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationResponse")]
    public PaginationResponse? PaginationResponse { get; init; }

    /// <summary>
    /// Distinct union of available start times. Note the following:
    /// * The times returned represent possibilities for scheduling a session, not necessarily currently scheduled sessions.
    /// * The response includes either all schedule types or those filtered by supplying <c>ScheduleType</c> or <c>SessionTypeIds</c>.
    /// * When more than one session type is requested, times from different scheduling grids are merged into this list.
    ///   Use <c>SessionTypeActiveSessionTimes</c> to tell which times belong to which session type.
    /// * Pagination describes this list only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveSessionTimes")]
    public IReadOnlyList<string>? ActiveSessionTimes { get; init; }

    /// <summary>
    /// Start times for each requested session type. Omitted when <c>SessionTypeIds</c> is not supplied.
    /// Each group's times are the times that session type offers, including when those grids are not
    /// subsets of each other. Increments are configured per program, so session types in the same
    /// program share a grid; the collection is still keyed by the session type ids on the request.
    /// This collection is the full set for the requested session types and is not paginated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeActiveSessionTimes")]
    public IReadOnlyList<SessionTypeActiveSessionTimes>? SessionTypeActiveSessionTimes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetActiveSessionTimesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaginationResponse.ValueEquals(other.PaginationResponse)
            && ActiveSessionTimes.ValueEquals(other.ActiveSessionTimes)
            && SessionTypeActiveSessionTimes.ValueEquals(other.SessionTypeActiveSessionTimes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaginationResponse);
        hash.AddValue(ActiveSessionTimes);
        hash.AddValue(SessionTypeActiveSessionTimes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
