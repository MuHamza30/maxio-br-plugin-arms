using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The unit of <c>ExpireAfter</c>.
/// Possible values are:
/// * Day
/// * Month
/// * Year
///
/// Null when acceptances never expire.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpireAfterUnit>))]
public sealed class ExpireAfterUnit : OpenStringEnum<ExpireAfterUnit>
{
    private ExpireAfterUnit(string value) : base(value)
    {
    }

    public static readonly ExpireAfterUnit Day = new("Day");

    public static readonly ExpireAfterUnit Month = new("Month");

    public static readonly ExpireAfterUnit Year = new("Year");

    public TResult Match<TResult>(Func<TResult> onDay,
        Func<TResult> onMonth,
        Func<TResult> onYear,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Day => onDay(),
            _ when this == Month => onMonth(),
            _ when this == Year => onYear(),
            _ => otherwise(Value)
        };

    public void Match(Action onDay, Action onMonth, Action onYear, Action<string> otherwise)
    {
        if (this == Day) onDay();
        else if (this == Month) onMonth();
        else if (this == Year) onYear();
        else otherwise(Value);
    }
}
