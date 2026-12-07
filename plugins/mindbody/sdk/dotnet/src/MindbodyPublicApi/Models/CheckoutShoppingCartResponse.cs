using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// The API Response model for Checkout Shopping Cart APIs
/// </summary>
public record CheckoutShoppingCartResponse
{
    /// <summary>
    /// Represents a shopping cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShoppingCart")]
    public ShoppingCart? ShoppingCart { get; init; }

    /// <summary>
    /// Contains information about the classes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Classes")]
    public IReadOnlyList<Class>? Classes { get; init; }

    /// <summary>
    /// Contains information about the appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Appointments")]
    public IReadOnlyList<Appointment>? Appointments { get; init; }

    /// <summary>
    /// Contains information about enrollment class schedules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enrollments")]
    public IReadOnlyList<ClassSchedule>? Enrollments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CheckoutShoppingCartResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ShoppingCart.ValueEquals(other.ShoppingCart)
            && Classes.ValueEquals(other.Classes)
            && Appointments.ValueEquals(other.Appointments)
            && Enrollments.ValueEquals(other.Enrollments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ShoppingCart);
        hash.AddValue(Classes);
        hash.AddValue(Appointments);
        hash.AddValue(Enrollments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
