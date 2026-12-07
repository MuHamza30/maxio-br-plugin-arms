using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Contains the booking’s payment status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BookingStatus>))]
public sealed class BookingStatus : OpenStringEnum<BookingStatus>
{
    private BookingStatus(string value) : base(value)
    {
    }

    public static readonly BookingStatus PaymentRequired = new("PaymentRequired");

    public static readonly BookingStatus BookAndPayLater = new("BookAndPayLater");

    public static readonly BookingStatus Free = new("Free");

    public TResult Match<TResult>(Func<TResult> onPaymentRequired,
        Func<TResult> onBookAndPayLater,
        Func<TResult> onFree,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaymentRequired => onPaymentRequired(),
            _ when this == BookAndPayLater => onBookAndPayLater(),
            _ when this == Free => onFree(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaymentRequired, Action onBookAndPayLater, Action onFree, Action<string> otherwise)
    {
        if (this == PaymentRequired) onPaymentRequired();
        else if (this == BookAndPayLater) onBookAndPayLater();
        else if (this == Free) onFree();
        else otherwise(Value);
    }
}
