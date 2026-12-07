using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetClientReferralTypesRequest
{
    /// <summary>
    /// When <c>true</c>, filters the results to include subtypes and inactive referral types.&lt;br /&gt;
    /// When <c>false</c>, includes no subtypes and only active types.
    /// Default:<b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeInactive")]
    public bool? IncludeInactive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
