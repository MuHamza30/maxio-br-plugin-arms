using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The type of resource (Staff or Room).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Staff = new("Staff");

    public static readonly TypeEnum Room = new("Room");

    public TResult Match<TResult>(Func<TResult> onStaff, Func<TResult> onRoom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Staff => onStaff(),
            _ when this == Room => onRoom(),
            _ => otherwise(Value)
        };

    public void Match(Action onStaff, Action onRoom, Action<string> otherwise)
    {
        if (this == Staff) onStaff();
        else if (this == Room) onRoom();
        else otherwise(Value);
    }
}
