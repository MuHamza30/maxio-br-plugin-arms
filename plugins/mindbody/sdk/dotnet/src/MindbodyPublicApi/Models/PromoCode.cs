using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record PromoCode
{
    /// <summary>
    /// ID of the promo code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionID")]
    public int? PromotionId { get; init; }

    /// <summary>
    /// Name of the promo code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The code of the promocode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// Indicates that promocode is active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// Discount for a promo code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Discount")]
    public Discount? Discount { get; init; }

    /// <summary>
    /// The promocode activation date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivationDate")]
    public DateTimeOffset? ActivationDate { get; init; }

    /// <summary>
    /// The promocode expiration date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The maximun number of uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxUses")]
    public int? MaxUses { get; init; }

    /// <summary>
    /// Number of Autopays
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAutopays")]
    public int? NumberOfAutopays { get; init; }

    /// <summary>
    /// The number of days a client has to use a promocode after they are no longer a prospect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaysAfterCloseDate")]
    public int? DaysAfterCloseDate { get; init; }

    /// <summary>
    /// Indicates if promocode to be redeemed online in consumer mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowOnline")]
    public bool? AllowOnline { get; init; }

    /// <summary>
    /// Promo code last modified date and time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDateTime")]
    public DateTimeOffset? LastModifiedDateTime { get; init; }

    /// <summary>
    /// What days the promo code can be used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaysValid")]
    public IReadOnlyList<DaysValid>? DaysValid { get; init; }

    /// <summary>
    /// Contains information about a promocode applicable items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicableItems")]
    public IReadOnlyList<ApplicableItem>? ApplicableItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromoCode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PromotionId.ValueEquals(other.PromotionId)
            && Name.ValueEquals(other.Name)
            && Code.ValueEquals(other.Code)
            && Active.ValueEquals(other.Active)
            && Discount.ValueEquals(other.Discount)
            && ActivationDate.ValueEquals(other.ActivationDate)
            && ExpirationDate.ValueEquals(other.ExpirationDate)
            && MaxUses.ValueEquals(other.MaxUses)
            && NumberOfAutopays.ValueEquals(other.NumberOfAutopays)
            && DaysAfterCloseDate.ValueEquals(other.DaysAfterCloseDate)
            && AllowOnline.ValueEquals(other.AllowOnline)
            && LastModifiedDateTime.ValueEquals(other.LastModifiedDateTime)
            && DaysValid.ValueEquals(other.DaysValid)
            && ApplicableItems.ValueEquals(other.ApplicableItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PromotionId);
        hash.AddValue(Name);
        hash.AddValue(Code);
        hash.AddValue(Active);
        hash.AddValue(Discount);
        hash.AddValue(ActivationDate);
        hash.AddValue(ExpirationDate);
        hash.AddValue(MaxUses);
        hash.AddValue(NumberOfAutopays);
        hash.AddValue(DaysAfterCloseDate);
        hash.AddValue(AllowOnline);
        hash.AddValue(LastModifiedDateTime);
        hash.AddValue(DaysValid);
        hash.AddValue(ApplicableItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
