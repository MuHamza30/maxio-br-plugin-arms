using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The payment method.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentMethod>))]
public sealed class PaymentMethod : OpenStringEnum<PaymentMethod>
{
    private PaymentMethod(string value) : base(value)
    {
    }

    public static readonly PaymentMethod Other = new("Other");

    public static readonly PaymentMethod CreditCard = new("CreditCard");

    public static readonly PaymentMethod DebitAccount = new("DebitAccount");

    public static readonly PaymentMethod Ach = new("ACH");

    public TResult Match<TResult>(Func<TResult> onOther,
        Func<TResult> onCreditCard,
        Func<TResult> onDebitAccount,
        Func<TResult> onAch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Other => onOther(),
            _ when this == CreditCard => onCreditCard(),
            _ when this == DebitAccount => onDebitAccount(),
            _ when this == Ach => onAch(),
            _ => otherwise(Value)
        };

    public void Match(Action onOther,
        Action onCreditCard,
        Action onDebitAccount,
        Action onAch,
        Action<string> otherwise)
    {
        if (this == Other) onOther();
        else if (this == CreditCard) onCreditCard();
        else if (this == DebitAccount) onDebitAccount();
        else if (this == Ach) onAch();
        else otherwise(Value);
    }
}
