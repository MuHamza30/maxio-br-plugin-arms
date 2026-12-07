using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Choice that decides whether the availablity should be publicly visible, masked or hidden.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicDisplay>))]
public sealed class PublicDisplay : OpenStringEnum<PublicDisplay>
{
    private PublicDisplay(string value) : base(value)
    {
    }

    public static readonly PublicDisplay Hide = new("Hide");

    public static readonly PublicDisplay Show = new("Show");

    public static readonly PublicDisplay Mask = new("Mask");

    public TResult Match<TResult>(Func<TResult> onHide,
        Func<TResult> onShow,
        Func<TResult> onMask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hide => onHide(),
            _ when this == Show => onShow(),
            _ when this == Mask => onMask(),
            _ => otherwise(Value)
        };

    public void Match(Action onHide, Action onShow, Action onMask, Action<string> otherwise)
    {
        if (this == Hide) onHide();
        else if (this == Show) onShow();
        else if (this == Mask) onMask();
        else otherwise(Value);
    }
}
