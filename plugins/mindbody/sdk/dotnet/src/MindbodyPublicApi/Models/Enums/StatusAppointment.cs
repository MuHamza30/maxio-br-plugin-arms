using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The status of this appointment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAppointment>))]
public sealed class StatusAppointment : OpenStringEnum<StatusAppointment>
{
    private StatusAppointment(string value) : base(value)
    {
    }

    public static readonly StatusAppointment Booked = new("Booked");

    public static readonly StatusAppointment Completed = new("Completed");

    public static readonly StatusAppointment Confirmed = new("Confirmed");

    public static readonly StatusAppointment Arrived = new("Arrived");

    public static readonly StatusAppointment NoShow = new("NoShow");

    public static readonly StatusAppointment Cancelled = new("Cancelled");

    public static readonly StatusAppointment LateCancelled = new("LateCancelled");

    public TResult Match<TResult>(Func<TResult> onBooked,
        Func<TResult> onCompleted,
        Func<TResult> onConfirmed,
        Func<TResult> onArrived,
        Func<TResult> onNoShow,
        Func<TResult> onCancelled,
        Func<TResult> onLateCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Booked => onBooked(),
            _ when this == Completed => onCompleted(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Arrived => onArrived(),
            _ when this == NoShow => onNoShow(),
            _ when this == Cancelled => onCancelled(),
            _ when this == LateCancelled => onLateCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onBooked,
        Action onCompleted,
        Action onConfirmed,
        Action onArrived,
        Action onNoShow,
        Action onCancelled,
        Action onLateCancelled,
        Action<string> otherwise)
    {
        if (this == Booked) onBooked();
        else if (this == Completed) onCompleted();
        else if (this == Confirmed) onConfirmed();
        else if (this == Arrived) onArrived();
        else if (this == NoShow) onNoShow();
        else if (this == Cancelled) onCancelled();
        else if (this == LateCancelled) onLateCancelled();
        else otherwise(Value);
    }
}
