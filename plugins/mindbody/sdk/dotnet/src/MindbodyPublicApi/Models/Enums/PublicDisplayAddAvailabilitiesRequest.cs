using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Sets the public display of the availability.&lt;br /&gt;&lt;ul&gt;&lt;li&gt;Show&lt;/li&gt;&lt;li&gt;Mask&lt;/li&gt;&lt;li&gt;Hide&lt;/li&gt;&lt;/ul&gt;
/// (optional) Defaults to Show.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicDisplayAddAvailabilitiesRequest>))]
public sealed class PublicDisplayAddAvailabilitiesRequest : OpenStringEnum<PublicDisplayAddAvailabilitiesRequest>
{
    private PublicDisplayAddAvailabilitiesRequest(string value) : base(value)
    {
    }

    public static readonly PublicDisplayAddAvailabilitiesRequest Hide = new("Hide");

    public static readonly PublicDisplayAddAvailabilitiesRequest Show = new("Show");

    public static readonly PublicDisplayAddAvailabilitiesRequest Mask = new("Mask");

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
