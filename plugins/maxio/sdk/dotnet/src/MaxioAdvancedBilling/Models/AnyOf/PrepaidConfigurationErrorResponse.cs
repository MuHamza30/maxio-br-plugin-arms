using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models.AnyOf;

[JsonConverter(typeof(PrepaidConfigurationErrorResponseConverter))]
public record PrepaidConfigurationErrorResponse
{
    private readonly Optional<ErrorListResponse1> _errorListResponse1Value;

    private readonly Optional<ErrorStringMapResponse1> _errorStringMapResponse1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private PrepaidConfigurationErrorResponse(Optional<ErrorListResponse1> errorListResponse1Value,
        Optional<ErrorStringMapResponse1> errorStringMapResponse1Value,
        Optional<UnknownArm> unknownValue)
    {
        _errorListResponse1Value = errorListResponse1Value;
        _errorStringMapResponse1Value = errorStringMapResponse1Value;
        _unknownValue = unknownValue;
    }

    public static PrepaidConfigurationErrorResponse ErrorListResponse1(ErrorListResponse1 value) =>
        new(Optional<ErrorListResponse1>.Some(value), default, default);

    public static PrepaidConfigurationErrorResponse ErrorStringMapResponse1(ErrorStringMapResponse1 value) =>
        new(default, Optional<ErrorStringMapResponse1>.Some(value), default);

    internal static PrepaidConfigurationErrorResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetErrorListResponse1([NotNullWhen(true)] out ErrorListResponse1? value) =>
        _errorListResponse1Value.TryGetValue(out value);

    public bool TryGetErrorStringMapResponse1([NotNullWhen(true)] out ErrorStringMapResponse1? value) =>
        _errorStringMapResponse1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PrepaidConfigurationErrorResponse(ErrorListResponse1 value) =>
        ErrorListResponse1(value);

    public static implicit operator PrepaidConfigurationErrorResponse(ErrorStringMapResponse1 value) =>
        ErrorStringMapResponse1(value);

    public TResult Match<TResult>(Func<ErrorListResponse1, TResult> onErrorListResponse1,
        Func<ErrorStringMapResponse1, TResult> onErrorStringMapResponse1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorListResponse1(out var errorListResponse1Value) => onErrorListResponse1(
                errorListResponse1Value),
            _ when TryGetErrorStringMapResponse1(out var errorStringMapResponse1Value) => onErrorStringMapResponse1(
                errorStringMapResponse1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PrepaidConfigurationErrorResponse)} holds no value.")
        };

    public void Match(Action<ErrorListResponse1> onErrorListResponse1,
        Action<ErrorStringMapResponse1> onErrorStringMapResponse1,
        Action<JsonElement> otherwise)
    {
        if (TryGetErrorListResponse1(out var errorListResponse1Value)) onErrorListResponse1(errorListResponse1Value);
        else if (TryGetErrorStringMapResponse1(out var errorStringMapResponse1Value)) onErrorStringMapResponse1(
            errorStringMapResponse1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PrepaidConfigurationErrorResponse)} holds no value.");
    }

    public virtual bool Equals(PrepaidConfigurationErrorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetErrorListResponse1(out var value) => other.TryGetErrorListResponse1(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetErrorStringMapResponse1(out var value) => other.TryGetErrorStringMapResponse1(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetErrorListResponse1(out var errorListResponse1Value))
        {
            hash.Add(0);
            hash.AddValue(errorListResponse1Value);
        }
        else if (TryGetErrorStringMapResponse1(out var errorStringMapResponse1Value))
        {
            hash.Add(1);
            hash.AddValue(errorStringMapResponse1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PrepaidConfigurationErrorResponseConverter : JsonConverter<PrepaidConfigurationErrorResponse>
{
    public override PrepaidConfigurationErrorResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ErrorListResponse1>(root, options, out var errorListResponse1Value))
        {
            return PrepaidConfigurationErrorResponse.ErrorListResponse1(errorListResponse1Value);
        }
        if (JsonSerializer.TryDeserialize<ErrorStringMapResponse1>(root, options, out var errorStringMapResponse1Value))
        {
            return PrepaidConfigurationErrorResponse.ErrorStringMapResponse1(errorStringMapResponse1Value);
        }
        return PrepaidConfigurationErrorResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        PrepaidConfigurationErrorResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetErrorListResponse1(out var errorListResponse1Value))
        {
            JsonSerializer.Serialize(writer, errorListResponse1Value, options);
        }
        else if (value.TryGetErrorStringMapResponse1(out var errorStringMapResponse1Value))
        {
            JsonSerializer.Serialize(writer, errorStringMapResponse1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(PrepaidConfigurationErrorResponse)} contains no valid value to serialize.");
        }
    }
}
