using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddArrivalRequest
{
    /// <summary>
    /// The ID of the requested client.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the location for the requested arrival.
    /// </summary>
    [JsonPropertyName("LocationId")]
    public required int LocationId { get; init; }

    /// <summary>
    /// The ID of the arrival program (service category) under which this arrival is to be logged. If this is not provided, the program ID of the first arrival pricing option found will be used.
    /// OPTIONAL: will take first payment found if not provided
    /// Default: <b>null</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArrivalTypeId")]
    public int? ArrivalTypeId { get; init; }

    /// <summary>
    /// The ID of the Lead Channel ID from lead management. If this is supplied then it will map lead channel on the lead management.
    /// If this is not supplied then it wont save anything.
    /// This parameters required to track the lead channel if new client added while adding arrival of client on non home location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeadChannelId")]
    public int? LeadChannelId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the arrival log is to be validated, but no new arrival data is added. When <c>false</c>, the arrival is logged and the database is affected.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
