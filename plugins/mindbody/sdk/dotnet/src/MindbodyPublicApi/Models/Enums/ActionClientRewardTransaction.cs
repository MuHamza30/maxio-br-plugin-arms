using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Indicates if rewards were earned or redeemed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionClientRewardTransaction>))]
public sealed class ActionClientRewardTransaction : OpenStringEnum<ActionClientRewardTransaction>
{
    private ActionClientRewardTransaction(string value) : base(value)
    {
    }

    public static readonly ActionClientRewardTransaction Earned = new("Earned");

    public static readonly ActionClientRewardTransaction Redeemed = new("Redeemed");

    public static readonly ActionClientRewardTransaction Returned = new("Returned");

    public static readonly ActionClientRewardTransaction Removed = new("Removed");

    public static readonly ActionClientRewardTransaction LateCanceled = new("LateCanceled");

    public TResult Match<TResult>(Func<TResult> onEarned,
        Func<TResult> onRedeemed,
        Func<TResult> onReturned,
        Func<TResult> onRemoved,
        Func<TResult> onLateCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Earned => onEarned(),
            _ when this == Redeemed => onRedeemed(),
            _ when this == Returned => onReturned(),
            _ when this == Removed => onRemoved(),
            _ when this == LateCanceled => onLateCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEarned,
        Action onRedeemed,
        Action onReturned,
        Action onRemoved,
        Action onLateCanceled,
        Action<string> otherwise)
    {
        if (this == Earned) onEarned();
        else if (this == Redeemed) onRedeemed();
        else if (this == Returned) onReturned();
        else if (this == Removed) onRemoved();
        else if (this == LateCanceled) onLateCanceled();
        else otherwise(Value);
    }
}
