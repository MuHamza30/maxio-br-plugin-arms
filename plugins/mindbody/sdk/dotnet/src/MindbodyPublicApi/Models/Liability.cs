using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Liability
{
    /// <summary>
    /// The date and time at which the client agreed to the liability waiver for the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgreementDate")]
    public DateTimeOffset? AgreementDate { get; init; }

    /// <summary>
    /// The client’s liability release status.&lt;br /&gt;
    /// When <c>true</c>, indicates that the client has agreed to the liability release for the business.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client has not agreed to the liability release for the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsReleased")]
    public bool? IsReleased { get; init; }

    /// <summary>
    /// An ID indicating who released liability for the client. If the client agreed to the liability waiver by signing into an account online, this value is <c>null</c>. If a staff member marked the waiver as signed on behalf of the client, it is the staff member’s ID. <c>0</c> indicates that the business owner marked the liability waiver as signed on behalf of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleasedBy")]
    public long? ReleasedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
