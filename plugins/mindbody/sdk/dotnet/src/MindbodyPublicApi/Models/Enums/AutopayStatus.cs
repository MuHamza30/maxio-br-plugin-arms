using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The status of the client’s autopay.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutopayStatus>))]
public sealed class AutopayStatus : OpenStringEnum<AutopayStatus>
{
    private AutopayStatus(string value) : base(value)
    {
    }

    public static readonly AutopayStatus Active = new("Active");

    public static readonly AutopayStatus Inactive = new("Inactive");

    public static readonly AutopayStatus Suspended = new("Suspended");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onSuspended, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
