using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateSiteClientIndexRequest
{
    /// <summary>
    /// The ID of the client index.
    /// </summary>
    [JsonPropertyName("ClientIndexID")]
    public required int ClientIndexId { get; init; }

    /// <summary>
    /// The name of the client index.
    /// </summary>
    [JsonPropertyName("ClientIndexName")]
    public required string ClientIndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates if Client Index is Active
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// Indicates if Client Index is shown on a new client profile
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowOnNewClient")]
    public bool? ShowOnNewClient { get; init; }

    /// <summary>
    /// Indicates if Client Index is shown on Enrollement Roster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowOnEnrollmentRoster")]
    public bool? ShowOnEnrollmentRoster { get; init; }

    /// <summary>
    /// Indicates if Client Index can be edited on Enrollement Roster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EditOnEnrollmentRoster")]
    public bool? EditOnEnrollmentRoster { get; init; }

    /// <summary>
    /// Indicates sort order
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortOrder")]
    public int? SortOrder { get; init; }

    /// <summary>
    /// Indicates if Client Index is shown in consumer mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowInConsumerMode")]
    public bool? ShowInConsumerMode { get; init; }

    /// <summary>
    /// Indicates if the index is required when creating profiles in consumer mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredConsumerMode")]
    public bool? RequiredConsumerMode { get; init; }

    /// <summary>
    /// Indicates if the index is required when creating profiles in business mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredBizMode")]
    public bool? RequiredBizMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
