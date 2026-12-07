using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The status of this appointment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusItineraryEvent>))]
public sealed class StatusItineraryEvent : OpenStringEnum<StatusItineraryEvent>
{
    private StatusItineraryEvent(string value) : base(value)
    {
    }

    public static readonly StatusItineraryEvent None = new("None");

    public static readonly StatusItineraryEvent Requested = new("Requested");

    public static readonly StatusItineraryEvent Booked = new("Booked");

    public static readonly StatusItineraryEvent Completed = new("Completed");

    public static readonly StatusItineraryEvent Confirmed = new("Confirmed");

    public static readonly StatusItineraryEvent Arrived = new("Arrived");

    public static readonly StatusItineraryEvent NoShow = new("NoShow");

    public static readonly StatusItineraryEvent Cancelled = new("Cancelled");

    public static readonly StatusItineraryEvent LateCancelled = new("LateCancelled");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onRequested,
        Func<TResult> onBooked,
        Func<TResult> onCompleted,
        Func<TResult> onConfirmed,
        Func<TResult> onArrived,
        Func<TResult> onNoShow,
        Func<TResult> onCancelled,
        Func<TResult> onLateCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Requested => onRequested(),
            _ when this == Booked => onBooked(),
            _ when this == Completed => onCompleted(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Arrived => onArrived(),
            _ when this == NoShow => onNoShow(),
            _ when this == Cancelled => onCancelled(),
            _ when this == LateCancelled => onLateCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onRequested,
        Action onBooked,
        Action onCompleted,
        Action onConfirmed,
        Action onArrived,
        Action onNoShow,
        Action onCancelled,
        Action onLateCancelled,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Requested) onRequested();
        else if (this == Booked) onBooked();
        else if (this == Completed) onCompleted();
        else if (this == Confirmed) onConfirmed();
        else if (this == Arrived) onArrived();
        else if (this == NoShow) onNoShow();
        else if (this == Cancelled) onCancelled();
        else if (this == LateCancelled) onLateCancelled();
        else otherwise(Value);
    }
}
