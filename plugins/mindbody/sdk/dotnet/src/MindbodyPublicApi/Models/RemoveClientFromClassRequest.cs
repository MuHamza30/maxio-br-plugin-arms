using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record RemoveClientFromClassRequest
{
    /// <summary>
    /// The RSSID of the client to remove from the specified class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The Unique Id of the client to remove from the specified class
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// The ID of the class that you want to remove the client from.
    /// </summary>
    [JsonPropertyName("ClassId")]
    public required int ClassId { get; init; }

    /// <summary>
    /// When <c>true</c>, the request ensures that its parameters are valid without affecting real data.&lt;br /&gt;
    /// When <c>false</c>, the request performs as intended and may affect live client data.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be sent an email. Depending on the site and client settings, an email may or may not be sent.&lt;br /&gt;
    /// Default: <b>false</b>
    /// Note: When the Authorization header is passed and the SendEmail is set to <c>true</c>, then an email will be sent.
    /// When the Authorization header is passed and the SendEmail is set to <c>false</c>, then an email will not be sent.
    /// When the Authorization header is not passed and the SendEmail is set to either <c>true</c> or <c>false</c>, then an email will not be sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client is to be late cancelled from the class.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client is to be early cancelled from the class.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LateCancel")]
    public bool? LateCancel { get; init; }

    /// <summary>
    /// The ID of the client visit that you want to remove from the class.
    /// Default: <b>0</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitId")]
    public int? VisitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
