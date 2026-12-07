using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateClientVisitRequest
{
    /// <summary>
    /// The ID of the visit to be updated.
    /// </summary>
    [JsonPropertyName("VisitId")]
    public required int VisitId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the visit is eligible to be made up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Makeup")]
    public bool? Makeup { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has signed in for the visit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignedIn")]
    public bool? SignedIn { get; init; }

    /// <summary>
    /// The ID of the service to assign to the visit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientServiceId")]
    public int? ClientServiceId { get; init; }

    /// <summary>
    /// The execute code used to update this visit. Possible values are:
    /// * Cancel
    /// * Latecancel
    /// * Unlatecancel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Execute")]
    public string? Execute { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that test mode is enabled. When test mode is enabled, input information is validated, but not committed.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be sent an email for cancellations. Note that email is not sent unless the client has an email address and automatic emails have been set up correctly.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
