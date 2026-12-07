using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The action taken.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionVariantHxzhiv>))]
public sealed class ActionVariantHxzhiv : OpenStringEnum<ActionVariantHxzhiv>
{
    private ActionVariantHxzhiv(string value) : base(value)
    {
    }

    public static readonly ActionVariantHxzhiv None = new("None");

    public static readonly ActionVariantHxzhiv Added = new("Added");

    public static readonly ActionVariantHxzhiv Updated = new("Updated");

    public static readonly ActionVariantHxzhiv Failed = new("Failed");

    public static readonly ActionVariantHxzhiv Removed = new("Removed");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAdded,
        Func<TResult> onUpdated,
        Func<TResult> onFailed,
        Func<TResult> onRemoved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Added => onAdded(),
            _ when this == Updated => onUpdated(),
            _ when this == Failed => onFailed(),
            _ when this == Removed => onRemoved(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onAdded,
        Action onUpdated,
        Action onFailed,
        Action onRemoved,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Added) onAdded();
        else if (this == Updated) onUpdated();
        else if (this == Failed) onFailed();
        else if (this == Removed) onRemoved();
        else otherwise(Value);
    }
}
