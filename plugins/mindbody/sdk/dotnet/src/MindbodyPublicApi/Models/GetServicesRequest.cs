using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetServicesRequest
{
    /// <summary>
    /// Filters to pricing options with the specified program IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// Filters to the pricing options with the specified session types IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeIds")]
    public IReadOnlyList<int>? SessionTypeIds { get; init; }

    /// <summary>
    /// Filters to the pricing options with the specified IDs. In this context, service and pricing option are used interchangeably. These are the <c>PurchasedItems[].Id</c> returned from GET Sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceIds")]
    public IReadOnlyList<string>? ServiceIds { get; init; }

    /// <summary>
    /// Filters to the pricing options for the specified class ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public int? ClassId { get; init; }

    /// <summary>
    /// Filters to the pricing options for the specified class schedule ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleId")]
    public int? ClassScheduleId { get; init; }

    /// <summary>
    /// When <c>true</c>, filters the pricing options to display only those available for online purchase.
    /// This parameter is only applicable in Business Mode (when a staff authentication header is included) and ignored in Consumer Mode (when no authentication header is passed).
    /// &lt;br /&gt;Default: <c>false</c> (for staff users)
    /// &lt;br /&gt;Business Mode: This parameter controls the filtering behavior. Staff users can set this to <c>true</c>
    /// to show only pricing options that can be sold online, or <c>false</c> to show all available pricing options.
    /// &lt;br /&gt;Consumer Mode: This value is automatically set to <c>true</c> and cannot be overridden,
    /// ensuring consumers only see pricing options available for online purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SellOnline")]
    public bool? SellOnline { get; init; }

    /// <summary>
    /// When specified, for each returned pricing option, <c>TaxRate</c> and <c>TaxIncluded</c> are calculated according to the specified location. Note that this does not filter results to only services provided at the given location, and for locations where Value-Added Tax (VAT) rules apply, the <c>TaxRate</c> is set to zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that pricing options of related programs are omitted from the response.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HideRelatedPrograms")]
    public bool? HideRelatedPrograms { get; init; }

    /// <summary>
    /// Sets <c>Price</c> and <c>OnlinePrice</c> to the particular pricing of a specific staff member, if allowed by the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the filtered pricing option list includes discontinued pricing options.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeDiscontinued")]
    public bool? IncludeDiscontinued { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the filtered pricing option list includes sale in contract only pricing options.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeSaleInContractOnly")]
    public bool? IncludeSaleInContractOnly { get; init; }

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

    public virtual bool Equals(GetServicesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProgramIds.ValueEquals(other.ProgramIds)
            && SessionTypeIds.ValueEquals(other.SessionTypeIds)
            && ServiceIds.ValueEquals(other.ServiceIds)
            && ClassId.ValueEquals(other.ClassId)
            && ClassScheduleId.ValueEquals(other.ClassScheduleId)
            && SellOnline.ValueEquals(other.SellOnline)
            && LocationId.ValueEquals(other.LocationId)
            && HideRelatedPrograms.ValueEquals(other.HideRelatedPrograms)
            && StaffId.ValueEquals(other.StaffId)
            && IncludeDiscontinued.ValueEquals(other.IncludeDiscontinued)
            && IncludeSaleInContractOnly.ValueEquals(other.IncludeSaleInContractOnly)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProgramIds);
        hash.AddValue(SessionTypeIds);
        hash.AddValue(ServiceIds);
        hash.AddValue(ClassId);
        hash.AddValue(ClassScheduleId);
        hash.AddValue(SellOnline);
        hash.AddValue(LocationId);
        hash.AddValue(HideRelatedPrograms);
        hash.AddValue(StaffId);
        hash.AddValue(IncludeDiscontinued);
        hash.AddValue(IncludeSaleInContractOnly);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
