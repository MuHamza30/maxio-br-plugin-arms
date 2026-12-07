using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContentFormat>))]
public sealed class ContentFormat : OpenStringEnum<ContentFormat>
{
    private ContentFormat(string value) : base(value)
    {
    }

    public static readonly ContentFormat InPerson = new("InPerson");

    public static readonly ContentFormat Mindbody = new("Mindbody");

    public static readonly ContentFormat Other = new("Other");

    public TResult Match<TResult>(Func<TResult> onInPerson,
        Func<TResult> onMindbody,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InPerson => onInPerson(),
            _ when this == Mindbody => onMindbody(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onInPerson, Action onMindbody, Action onOther, Action<string> otherwise)
    {
        if (this == InPerson) onInPerson();
        else if (this == Mindbody) onMindbody();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
