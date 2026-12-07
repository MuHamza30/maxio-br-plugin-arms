using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the get reservation response
/// </summary>
public record GetReservationResponse
{
    /// <summary>
    /// Contains information about the reservation details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reservations")]
    public IReadOnlyList<Reservation>? Reservations { get; init; }

    /// <summary>
    /// Contains information about the pagination used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pagination")]
    public PaginationModel? Pagination { get; init; }

    /// <summary>
    /// Contains information about the response message detail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResponseDetails")]
    public ResponseDetails? ResponseDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetReservationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Reservations.ValueEquals(other.Reservations)
            && Pagination.ValueEquals(other.Pagination)
            && ResponseDetails.ValueEquals(other.ResponseDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Reservations);
        hash.AddValue(Pagination);
        hash.AddValue(ResponseDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
