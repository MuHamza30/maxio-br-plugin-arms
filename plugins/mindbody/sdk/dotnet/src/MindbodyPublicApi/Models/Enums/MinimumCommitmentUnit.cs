using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Minimum commitment unit type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MinimumCommitmentUnit>))]
public sealed class MinimumCommitmentUnit : OpenStringEnum<MinimumCommitmentUnit>
{
    private MinimumCommitmentUnit(string value) : base(value)
    {
    }

    public static readonly MinimumCommitmentUnit Weeks = new("Weeks");

    public static readonly MinimumCommitmentUnit Months = new("Months");

    public static readonly MinimumCommitmentUnit Years = new("Years");

    public TResult Match<TResult>(Func<TResult> onWeeks,
        Func<TResult> onMonths,
        Func<TResult> onYears,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Weeks => onWeeks(),
            _ when this == Months => onMonths(),
            _ when this == Years => onYears(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeeks, Action onMonths, Action onYears, Action<string> otherwise)
    {
        if (this == Weeks) onWeeks();
        else if (this == Months) onMonths();
        else if (this == Years) onYears();
        else otherwise(Value);
    }
}
