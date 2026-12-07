using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CheckoutItemWrapper
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Item")]
    public CheckoutItem? Item { get; init; }

    /// <summary>
    /// Sales Notes for the product
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesNotes")]
    public string? SalesNotes { get; init; }

    /// <summary>
    /// The amount the item is discounted. This parameter is ignored for packages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscountAmount")]
    public double? DiscountAmount { get; init; }

    /// <summary>
    /// A list of appointments to be booked then paid for by this item. This parameter applies only to pricing option items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentBookingRequests")]
    public IReadOnlyList<CheckoutAppointmentBookingRequest>? AppointmentBookingRequests { get; init; }

    /// <summary>
    /// A list of enrollment IDs that this item is to pay for. This parameter applies only to pricing option items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnrollmentIds")]
    public IReadOnlyList<int>? EnrollmentIds { get; init; }

    /// <summary>
    /// A list of class IDs that this item is to pay for. This parameter applies only to pricing option items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassIds")]
    public IReadOnlyList<int>? ClassIds { get; init; }

    /// <summary>
    /// A list of course IDs that this item is to pay for. This parameter applies only to pricing option items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CourseIds")]
    public IReadOnlyList<long>? CourseIds { get; init; }

    /// <summary>
    /// A list of visit IDs that this item is to pay for. This parameter applies only to pricing option items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitIds")]
    public IReadOnlyList<long>? VisitIds { get; init; }

    /// <summary>
    /// A list of appointment IDs that this item is to reconcile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentIds")]
    public IReadOnlyList<long>? AppointmentIds { get; init; }

    /// <summary>
    /// The item’s unique ID within the cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The number of this item to be purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quantity")]
    public int? Quantity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CheckoutItemWrapper? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Item.ValueEquals(other.Item)
            && SalesNotes.ValueEquals(other.SalesNotes)
            && DiscountAmount.ValueEquals(other.DiscountAmount)
            && AppointmentBookingRequests.ValueEquals(other.AppointmentBookingRequests)
            && EnrollmentIds.ValueEquals(other.EnrollmentIds)
            && ClassIds.ValueEquals(other.ClassIds)
            && CourseIds.ValueEquals(other.CourseIds)
            && VisitIds.ValueEquals(other.VisitIds)
            && AppointmentIds.ValueEquals(other.AppointmentIds)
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
        hash.AddValue(AppointmentBookingRequests);
        hash.AddValue(EnrollmentIds);
        hash.AddValue(ClassIds);
        hash.AddValue(CourseIds);
        hash.AddValue(VisitIds);
        hash.AddValue(AppointmentIds);
        hash.AddValue(Id);
        hash.AddValue(Quantity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
