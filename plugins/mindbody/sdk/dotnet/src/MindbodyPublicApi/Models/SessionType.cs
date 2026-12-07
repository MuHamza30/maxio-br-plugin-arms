using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// SessionType contains information about the session types in a business.
/// </summary>
public record SessionType
{
    /// <summary>
    /// Contains the class description session type. Possible values are:
    /// * All
    /// * Class
    /// * Enrollment
    /// * Appointment
    /// * Resource
    /// * Media
    /// * Arrival
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeSessionType? Type { get; init; }

    /// <summary>
    /// The default amount of time that a session of this type typically lasts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultTimeLength")]
    public int? DefaultTimeLength { get; init; }

    /// <summary>
    /// The amount of time that a session of this type will last for a specific Staff (when applicable.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffTimeLength")]
    public int? StaffTimeLength { get; init; }

    /// <summary>
    /// This session type’s unique ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The name of this session type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The online description associated with the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlineDescription")]
    public string? OnlineDescription { get; init; }

    /// <summary>
    /// The number of sessions that this session type deducts from the pricing option used to pay for this type of session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumDeducted")]
    public int? NumDeducted { get; init; }

    /// <summary>
    /// This session type’s service category ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramId")]
    public int? ProgramId { get; init; }

    /// <summary>
    /// This session type’s category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public string? Category { get; init; }

    /// <summary>
    /// This session type’s category ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoryId")]
    public int? CategoryId { get; init; }

    /// <summary>
    /// This session type’s subcategory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subcategory")]
    public string? Subcategory { get; init; }

    /// <summary>
    /// This session type’s subcategory ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubcategoryId")]
    public int? SubcategoryId { get; init; }

    /// <summary>
    /// This session type’s Add On Flag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableForAddOn")]
    public bool? AvailableForAddOn { get; init; }

    /// <summary>
    /// When true, this session type requires a resource to be booked.
    /// Only relevant when the site has resource booking enabled (see GET /appointment/appointmentoptions, UseResourcesForAppointments).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRequired")]
    public bool? ResourceRequired { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
