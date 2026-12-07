using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the PickASpot classes.
/// </summary>
public record PickASpotClass
{
    /// <summary>
    /// The unique ID of the Site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The unique ID of the Location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The unique ID of the Class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public string? ClassId { get; init; }

    /// <summary>
    /// The unique Class external ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassExternalId")]
    public string? ClassExternalId { get; init; }

    /// <summary>
    /// Contains the class name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassName")]
    public string? ClassName { get; init; }

    /// <summary>
    /// Class start time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassStartTime")]
    public DateTimeOffset? ClassStartTime { get; init; }

    /// <summary>
    /// Class end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassEndTime")]
    public DateTimeOffset? ClassEndTime { get; init; }

    /// <summary>
    /// Contains information about the Class maximum capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassMaximumCapacity")]
    public int? ClassMaximumCapacity { get; init; }

    /// <summary>
    /// The unique Room ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoomId")]
    public string? RoomId { get; init; }

    /// <summary>
    /// Contains information about the spot details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Spots")]
    public Spot? Spots { get; init; }

    /// <summary>
    /// Contains information about the reservation collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reservations")]
    public IReadOnlyList<Reservation>? Reservations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PickASpotClass? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SiteId.ValueEquals(other.SiteId)
            && LocationId.ValueEquals(other.LocationId)
            && ClassId.ValueEquals(other.ClassId)
            && ClassExternalId.ValueEquals(other.ClassExternalId)
            && ClassName.ValueEquals(other.ClassName)
            && ClassStartTime.ValueEquals(other.ClassStartTime)
            && ClassEndTime.ValueEquals(other.ClassEndTime)
            && ClassMaximumCapacity.ValueEquals(other.ClassMaximumCapacity)
            && RoomId.ValueEquals(other.RoomId)
            && Spots.ValueEquals(other.Spots)
            && Reservations.ValueEquals(other.Reservations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SiteId);
        hash.AddValue(LocationId);
        hash.AddValue(ClassId);
        hash.AddValue(ClassExternalId);
        hash.AddValue(ClassName);
        hash.AddValue(ClassStartTime);
        hash.AddValue(ClassEndTime);
        hash.AddValue(ClassMaximumCapacity);
        hash.AddValue(RoomId);
        hash.AddValue(Spots);
        hash.AddValue(Reservations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
