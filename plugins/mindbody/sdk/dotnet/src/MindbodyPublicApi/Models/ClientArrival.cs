using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record ClientArrival
{
    /// <summary>
    /// Arrival program id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArrivalProgramID")]
    public int? ArrivalProgramId { get; init; }

    /// <summary>
    /// Arrival program name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArrivalProgramName")]
    public string? ArrivalProgramName { get; init; }

    /// <summary>
    /// Property to check client can access arrival service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CanAccess")]
    public bool? CanAccess { get; init; }

    /// <summary>
    /// List of locations where arrival service can availed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationsIDs")]
    public IReadOnlyList<int>? LocationsIDs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientArrival? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArrivalProgramId.ValueEquals(other.ArrivalProgramId)
            && ArrivalProgramName.ValueEquals(other.ArrivalProgramName)
            && CanAccess.ValueEquals(other.CanAccess)
            && LocationsIDs.ValueEquals(other.LocationsIDs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArrivalProgramId);
        hash.AddValue(ArrivalProgramName);
        hash.AddValue(CanAccess);
        hash.AddValue(LocationsIDs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
