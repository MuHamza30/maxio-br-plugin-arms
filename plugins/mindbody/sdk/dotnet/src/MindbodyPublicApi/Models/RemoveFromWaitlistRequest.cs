using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record RemoveFromWaitlistRequest
{
    /// <summary>
    /// A list of <c>WaitlistEntryIds</c> to remove from the waiting list.
    /// </summary>
    [JsonPropertyName("WaitlistEntryIds")]
    public required IReadOnlyList<int> WaitlistEntryIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoveFromWaitlistRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WaitlistEntryIds.ValueEquals(other.WaitlistEntryIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WaitlistEntryIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
