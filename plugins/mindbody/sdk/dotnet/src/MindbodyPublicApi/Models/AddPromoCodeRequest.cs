using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddPromoCodeRequest
{
    /// <summary>
    /// The code of the promocode.
    /// </summary>
    [JsonPropertyName("Code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the promocode.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates that promocode is active. Default: <b>true</b>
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
    /// The date of the promocode activation. Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivationDate")]
    public DateTimeOffset? ActivationDate { get; init; }

    /// <summary>
    /// The date of the promocode expiration. Default: <b>a months from today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The maximun number of uses. A use is considered a single sale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxUses")]
    public int? MaxUses { get; init; }

    /// <summary>
    /// The number of days a client has to use a promocode after they are no longer a prospect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaysAfterCloseDate")]
    public int? DaysAfterCloseDate { get; init; }

    /// <summary>
    /// Indicates if promocode can be redeemed online in consumer mode. Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowOnline")]
    public bool? AllowOnline { get; init; }

    /// <summary>
    /// Indicates what days of the week promocode is valid. Defaults to 7 days of the week. Possible values are:
    /// * Monday
    /// * Tuesday
    /// * Wednesday
    /// * Thursday
    /// * Friday
    /// * Saturday
    /// * Sunday
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaysValid")]
    public IReadOnlyList<string>? DaysValid { get; init; }

    /// <summary>
    /// Contains information about a promocode applicable items.
    /// See ApplicableItems for a details of the <c>ApplicableItems</c> object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicableItems")]
    public IReadOnlyList<ApplicableItem>? ApplicableItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddPromoCodeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Name.ValueEquals(other.Name)
            && Active.ValueEquals(other.Active)
            && Discount.ValueEquals(other.Discount)
            && ActivationDate.ValueEquals(other.ActivationDate)
            && ExpirationDate.ValueEquals(other.ExpirationDate)
            && MaxUses.ValueEquals(other.MaxUses)
            && DaysAfterCloseDate.ValueEquals(other.DaysAfterCloseDate)
            && AllowOnline.ValueEquals(other.AllowOnline)
            && DaysValid.ValueEquals(other.DaysValid)
            && ApplicableItems.ValueEquals(other.ApplicableItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Name);
        hash.AddValue(Active);
        hash.AddValue(Discount);
        hash.AddValue(ActivationDate);
        hash.AddValue(ExpirationDate);
        hash.AddValue(MaxUses);
        hash.AddValue(DaysAfterCloseDate);
        hash.AddValue(AllowOnline);
        hash.AddValue(DaysValid);
        hash.AddValue(ApplicableItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
