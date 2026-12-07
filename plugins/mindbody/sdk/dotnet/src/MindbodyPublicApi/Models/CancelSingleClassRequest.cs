using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CancelSingleClassRequest
{
    /// <summary>
    /// Class ID to lookup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassID")]
    public long? ClassId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this class is hidden when cancelled.
    /// When <c>false</c>, indicates that this class is not hidden when cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HideCancel")]
    public bool? HideCancel { get; init; }

    /// <summary>
    /// When <c>true</c>, sends the client an automatic email about the cancellation, if the client has opted to receive email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendClientEmail")]
    public bool? SendClientEmail { get; init; }

    /// <summary>
    /// When <c>true</c>, sends the staff an automatic email about the cancellation, if the staff has opted to receive email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendStaffEmail")]
    public bool? SendStaffEmail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
