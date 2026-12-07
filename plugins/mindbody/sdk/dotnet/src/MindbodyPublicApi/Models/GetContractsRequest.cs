using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request query information for GET sale/contracts endpoint
/// </summary>
public record GetContractsRequest
{
    /// <summary>
    /// When included, the response only contains details about the specified contract IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractIds")]
    public IReadOnlyList<int>? ContractIds { get; init; }

    /// <summary>
    /// When <c>true</c>, the response only contains details about contracts and AutoPay options that can be sold online.
    ///  When <c>false</c>, all contracts are returned.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoldOnline")]
    public bool? SoldOnline { get; init; }

    /// <summary>
    /// The ID of the location that has the requested contracts and AutoPay options.
    /// </summary>
    [JsonPropertyName("LocationId")]
    public required int LocationId { get; init; }

    /// <summary>
    /// The ID of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// PromoCode to apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromoCode")]
    public string? PromoCode { get; init; }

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

    public virtual bool Equals(GetContractsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContractIds.ValueEquals(other.ContractIds)
            && SoldOnline.ValueEquals(other.SoldOnline)
            && LocationId.ValueEquals(other.LocationId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && PromoCode.ValueEquals(other.PromoCode)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContractIds);
        hash.AddValue(SoldOnline);
        hash.AddValue(LocationId);
        hash.AddValue(UniqueClientId);
        hash.AddValue(PromoCode);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
