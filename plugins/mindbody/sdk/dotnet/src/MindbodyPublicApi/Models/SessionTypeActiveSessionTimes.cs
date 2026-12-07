using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record SessionTypeActiveSessionTimes
{
    /// <summary>
    /// Session type whose start times are listed in {Mindbody.PublicApi.Dto.Models.V6.AppointmentController.SessionTypeActiveSessionTimes.ActiveSessionTimes}.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// Start times that this session type offers. Empty when the session type has no active times
    /// in the requested window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveSessionTimes")]
    public IReadOnlyList<string>? ActiveSessionTimes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionTypeActiveSessionTimes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionTypeId.ValueEquals(other.SessionTypeId)
            && ActiveSessionTimes.ValueEquals(other.ActiveSessionTimes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionTypeId);
        hash.AddValue(ActiveSessionTimes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
