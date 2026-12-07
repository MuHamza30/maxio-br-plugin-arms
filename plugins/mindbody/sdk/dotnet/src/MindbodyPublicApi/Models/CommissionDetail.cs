using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CommissionDetail
{
    /// <summary>
    /// The type of commission earned. Possible values are:
    /// * ItemStandardPercentageCommission
    /// * ItemStandardFlatCommission
    /// * ItemPromotionalPercentageCommission
    /// * ItemPromotionalFlatCommission
    /// * StaffStandardPercentageCommission
    /// * StaffStandardFlatCommission
    /// * StaffPromotionalPercentageCommission
    /// * StaffPromotionalFlatCommission
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommissionType")]
    public string? CommissionType { get; init; }

    /// <summary>
    /// The portion of <c>Earnings</c> earned by this <c>CommissionType</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommissionEarnings")]
    public double? CommissionEarnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
