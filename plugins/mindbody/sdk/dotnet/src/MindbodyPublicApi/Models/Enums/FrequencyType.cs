using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The class schedule recurrence type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FrequencyType>))]
public sealed class FrequencyType : OpenStringEnum<FrequencyType>
{
    private FrequencyType(string value) : base(value)
    {
    }

    public static readonly FrequencyType Daily = new("Daily");

    public static readonly FrequencyType Weekly = new("Weekly");

    public static readonly FrequencyType Monthly = new("Monthly");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onWeekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
