using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ScheduleTypeVariantDxpkvq>))]
public sealed class ScheduleTypeVariantDxpkvq : OpenStringEnum<ScheduleTypeVariantDxpkvq>
{
    private ScheduleTypeVariantDxpkvq(string value) : base(value)
    {
    }

    public static readonly ScheduleTypeVariantDxpkvq All = new("All");

    public static readonly ScheduleTypeVariantDxpkvq Class = new("Class");

    public static readonly ScheduleTypeVariantDxpkvq Enrollment = new("Enrollment");

    public static readonly ScheduleTypeVariantDxpkvq Appointment = new("Appointment");

    public static readonly ScheduleTypeVariantDxpkvq Resource = new("Resource");

    public static readonly ScheduleTypeVariantDxpkvq Media = new("Media");

    public static readonly ScheduleTypeVariantDxpkvq Arrival = new("Arrival");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onClass,
        Func<TResult> onEnrollment,
        Func<TResult> onAppointment,
        Func<TResult> onResource,
        Func<TResult> onMedia,
        Func<TResult> onArrival,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Class => onClass(),
            _ when this == Enrollment => onEnrollment(),
            _ when this == Appointment => onAppointment(),
            _ when this == Resource => onResource(),
            _ when this == Media => onMedia(),
            _ when this == Arrival => onArrival(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onClass,
        Action onEnrollment,
        Action onAppointment,
        Action onResource,
        Action onMedia,
        Action onArrival,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Class) onClass();
        else if (this == Enrollment) onEnrollment();
        else if (this == Appointment) onAppointment();
        else if (this == Resource) onResource();
        else if (this == Media) onMedia();
        else if (this == Arrival) onArrival();
        else otherwise(Value);
    }
}
