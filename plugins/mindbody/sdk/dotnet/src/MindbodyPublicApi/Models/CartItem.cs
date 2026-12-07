using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CartItem
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Item")]
    public IReadOnlyDictionary<string, JsonElement>? Item
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Sales Notes for the Product Purcahsed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesNotes")]
    public string? SalesNotes { get; init; }

    /// <summary>
    /// The amount of the discount applied to the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscountAmount")]
    public double? DiscountAmount { get; init; }

    /// <summary>
    /// The IDs of the booked classes, enrollments, or courses that were reconciled by this cart item. This list is only returned if a valid visit ID was passed in the request’s <c>VisitIds</c> list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitIds")]
    public IReadOnlyList<long>? VisitIds { get; init; }

    /// <summary>
    /// Gets or sets the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentIds")]
    public IReadOnlyList<long>? AppointmentIds { get; init; }

    /// <summary>
    /// The IDs of the appointments that were reconciled by this cart item. This list is only returned if a valid appointment ID was passed in the request’s <c>AppointmentIds</c> list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Appointments")]
    public IReadOnlyList<Appointment>? Appointments { get; init; }

    /// <summary>
    /// The item’s ID in the current cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The quantity of the item being purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quantity")]
    public int? Quantity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CartItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Item.ValueEquals(other.Item)
            && SalesNotes.ValueEquals(other.SalesNotes)
            && DiscountAmount.ValueEquals(other.DiscountAmount)
            && VisitIds.ValueEquals(other.VisitIds)
            && AppointmentIds.ValueEquals(other.AppointmentIds)
            && Appointments.ValueEquals(other.Appointments)
            && Id.ValueEquals(other.Id)
            && Quantity.ValueEquals(other.Quantity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Item);
        hash.AddValue(SalesNotes);
        hash.AddValue(DiscountAmount);
        hash.AddValue(VisitIds);
        hash.AddValue(AppointmentIds);
        hash.AddValue(Appointments);
        hash.AddValue(Id);
        hash.AddValue(Quantity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
