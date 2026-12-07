using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Specifies how this pricing option is configured to activate.
/// This value reflects the activation behavior defined in the Core system when the pricing option was created.
/// Use this field to determine whether the ActiveDate represents the purchase date
/// or a future date pending the client's first visit.
/// Possible values:
/// - OnFirstVisit: The pricing option activates on the client's first visit (check-in) after purchase.
///   The ActiveDate is set to the date of that first visit.
///   Until the client checks in, the ActiveDate may be null or set to a future/placeholder date.
/// - OnPurchase: The pricing option activates immediately upon purchase.
///   The ActiveDate is set to the purchase date.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivationType>))]
public sealed class ActivationType : OpenStringEnum<ActivationType>
{
    private ActivationType(string value) : base(value)
    {
    }

    public static readonly ActivationType OnFirstVisit = new("OnFirstVisit");

    public static readonly ActivationType OnPurchase = new("OnPurchase");

    public TResult Match<TResult>(Func<TResult> onOnFirstVisit,
        Func<TResult> onOnPurchase,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnFirstVisit => onOnFirstVisit(),
            _ when this == OnPurchase => onOnPurchase(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnFirstVisit, Action onOnPurchase, Action<string> otherwise)
    {
        if (this == OnFirstVisit) onOnFirstVisit();
        else if (this == OnPurchase) onOnPurchase();
        else otherwise(Value);
    }
}
