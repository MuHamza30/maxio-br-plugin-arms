using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a request to retrieve client services with various filtering options.
/// Note: if you want to request for a single client, use UniqueClientId or ClientId. For multiple clients, use UniqueClientIds or ClientIds.
/// </summary>
public record GetClientServicesRequest
{
    /// <summary>
    /// The ID of the client to query. The results are a list of pricing options that the client has purchased. Note that “service” and “pricing option” are synonymous in this section of the documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The unique ID of the client to query. Note that UniqueClientId takes precedence over ClientId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// The IDs of the clients to query. The results are a list of pricing options that the clients have purchased.
    /// ClientId parameter takes priority over ClientIds due to backward compatibility.
    /// So if you want to use ClientIds, then ClientId needs to be empty.
    /// Either of ClientId or ClientIds need to be specified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIds")]
    public IReadOnlyList<string>? ClientIds { get; init; }

    /// <summary>
    /// The Unique IDs of the clients to query. Note that UniqueClientIds collection takes precedence over ClientIds collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientIds")]
    public IReadOnlyList<long>? UniqueClientIds { get; init; }

    /// <summary>
    /// Filters results to only those pricing options that can be used to pay for this class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public int? ClassId { get; init; }

    /// <summary>
    /// Filters results to pricing options that belong to one of the given program IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// Filters results to pricing options that will pay for the given session type ID. Use this to find pricing options that will pay for a specific appointment type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// Filters results to pricing options that can be used at the listed location IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIds")]
    public IReadOnlyList<int>? LocationIds { get; init; }

    /// <summary>
    /// A filter on the minimum number of visits a service can pay for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitCount")]
    public int? VisitCount { get; init; }

    /// <summary>
    /// Filters results to pricing options that are purchased on or after this date.
    /// Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Filters results to pricing options that are purchased on or before this date.
    ///  Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// When <c>true</c>, includes active services only.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowActiveOnly")]
    public bool? ShowActiveOnly { get; init; }

    /// <summary>
    /// Used to retrieve client pricing options from multiple sites within an organization. Scalar requests search a maximum of ten associated sites unless <c>IgnoreCrossRegionalSiteLimit</c> is <c>true</c>, and can use <c>ClientAssociatedSitesOffset</c> to search additional sites. Collection requests fail when they resolve to more than ten sites and require an offset of 0; <c>IgnoreCrossRegionalSiteLimit</c> does not bypass that collection cap. Callers whose collection resolves to more than ten sites must retain or retry the scalar flow with <c>IgnoreCrossRegionalSiteLimit=true</c>. You can use <c>CrossRegionalClientAssociations</c> from <c>GET CrossRegionalClientAssociations</c> to determine how many sites a scalar client is associated with. A <c>SiteID</c> is returned in <c>ClientServices</c> when <c>CrossRegionalLookup</c> is <c>true</c>.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalLookup")]
    public bool? CrossRegionalLookup { get; init; }

    /// <summary>
    /// For scalar requests, specifies whether the cross-regional site limit should be ignored. Collection requests fail when they resolve to more than ten sites; this value never bypasses that cap. Callers that need more than ten resolved sites must retain or retry the scalar flow with this value set to <c>true</c>.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IgnoreCrossRegionalSiteLimit")]
    public bool? IgnoreCrossRegionalSiteLimit { get; init; }

    /// <summary>
    /// Used by scalar cross-regional requests when a client is associated with more than ten sites. To change which ten sites are searched, change this offset value. Collection cross-regional requests require a value of 0. A value of 0 means that no sites are skipped and the first ten sites are returned. You can use the <c>CrossRegionalClientAssociations</c> value from <c>GET CrossRegionalClientAssociations</c> to determine how many sites the client is associated with. Note that you must always have <c>CrossRegionalLookup</c> set to <c>true</c> to use this parameter.&lt;br /&gt;
    /// Default: <b>0</b>
    ///
    /// For example, if a client is associated with 25 sites, you need to call <c>GetClientServices</c> three times, as follows:
    /// * Use <c>GET CrossRegionalClientAssociations</c> to determine how many sites a client is associated with, which tells you how many additional calls you need to make.
    /// * Either omit <c>ClientAssociatedSitesOffset</c> or set it to 0 to return the client’s services (pricing options) from sites 1-10.
    /// * Set <c>ClientAssociatedSitesOffset</c> to 10 to return the client pricing options from sites 11-20
    /// * Set <c>ClientAssociatedSitesOffset</c> to 20 to return the client pricing options from sites 21-25
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAssociatedSitesOffset")]
    public int? ClientAssociatedSitesOffset { get; init; }

    /// <summary>
    /// When this flag is set to <c>true</c>, will exclude inactive sites from the response.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeInactiveSites")]
    public bool? ExcludeInactiveSites { get; init; }

    /// <summary>
    /// When this flag is set to <c>true</c>, the date filtering will use activate date to filter the pricing options.
    /// When this flag is set to <c>false</c>, the date filtering will use purchase date to filter the pricing options.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseActivateDate")]
    public bool? UseActivateDate { get; init; }

    /// <summary>
    /// Filters results to pricing options which are associated with one of the ClassScheduleIDs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleID")]
    public IReadOnlyList<int>? ClassScheduleId { get; init; }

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

    public virtual bool Equals(GetClientServicesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && ClientIds.ValueEquals(other.ClientIds)
            && UniqueClientIds.ValueEquals(other.UniqueClientIds)
            && ClassId.ValueEquals(other.ClassId)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && LocationIds.ValueEquals(other.LocationIds)
            && VisitCount.ValueEquals(other.VisitCount)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && ShowActiveOnly.ValueEquals(other.ShowActiveOnly)
            && CrossRegionalLookup.ValueEquals(other.CrossRegionalLookup)
            && IgnoreCrossRegionalSiteLimit.ValueEquals(other.IgnoreCrossRegionalSiteLimit)
            && ClientAssociatedSitesOffset.ValueEquals(other.ClientAssociatedSitesOffset)
            && ExcludeInactiveSites.ValueEquals(other.ExcludeInactiveSites)
            && UseActivateDate.ValueEquals(other.UseActivateDate)
            && ClassScheduleId.ValueEquals(other.ClassScheduleId)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(UniqueClientId);
        hash.AddValue(ClientIds);
        hash.AddValue(UniqueClientIds);
        hash.AddValue(ClassId);
        hash.AddValue(ProgramIds);
        hash.AddValue(SessionTypeId);
        hash.AddValue(LocationIds);
        hash.AddValue(VisitCount);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(ShowActiveOnly);
        hash.AddValue(CrossRegionalLookup);
        hash.AddValue(IgnoreCrossRegionalSiteLimit);
        hash.AddValue(ClientAssociatedSitesOffset);
        hash.AddValue(ExcludeInactiveSites);
        hash.AddValue(UseActivateDate);
        hash.AddValue(ClassScheduleId);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
