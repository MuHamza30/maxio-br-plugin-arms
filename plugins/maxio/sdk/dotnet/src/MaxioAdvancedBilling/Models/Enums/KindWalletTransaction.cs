using System;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Enum;

namespace MaxioAdvancedBilling.Models.Enums;

/// <summary>
/// Determines the direction of the movement. The amount itself is always sent positive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KindWalletTransaction>))]
public sealed class KindWalletTransaction : OpenStringEnum<KindWalletTransaction>
{
    private KindWalletTransaction(string value) : base(value)
    {
    }

    public static readonly KindWalletTransaction Grant = new("grant");

    public static readonly KindWalletTransaction Debit = new("debit");

    public TResult Match<TResult>(Func<TResult> onGrant, Func<TResult> onDebit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Grant => onGrant(),
            _ when this == Debit => onDebit(),
            _ => otherwise(Value)
        };

    public void Match(Action onGrant, Action onDebit, Action<string> otherwise)
    {
        if (this == Grant) onGrant();
        else if (this == Debit) onDebit();
        else otherwise(Value);
    }
}
