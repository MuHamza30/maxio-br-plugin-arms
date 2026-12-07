using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record DeleteContactLogRequest
{
    /// <summary>
    /// The client ID of the client whose Contact Log is being deleted.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Contact Log ID.
    /// </summary>
    [JsonPropertyName("ContactLogId")]
    public required long ContactLogId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is a test request and no data is inserted into the subscriber’s database.
    /// When <c>false</c>, the database is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
