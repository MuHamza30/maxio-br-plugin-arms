using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a pricing option (service) on a client's account, including activation behavior details.
/// This model extends ClientService to include additional fields that describe
/// how and when the pricing option becomes active for use.
///
/// For more information about pricing option activation, see the following support articles:
/// - <see href="https://support.mindbodyonline.com/s/article/203268693-How-do-I-adjust-a-pricing-option-that-activates-on-the-date-of-client-s-first-visit-to-cover-a-visit-before-its-activation-date">How to change a pricing option activation date set to begin on the client's first visit</see>
/// - <see href="https://support.mindbodyonline.com/s/article/Offset-Activation">How to set offset activation dates for contracts</see>
/// - <see href="https://support.mindbodyonline.com/s/article/How-do-I-expire-terminate-an-unused-pricing-option-that-activates-on-date-of-first-visit">How do I expire or terminate an unused pricing option that activates on the date of the first visit</see>
/// - <see href="https://support.mindbodyonline.com/s/article/203257593-What-are-the-differences-between-the-different-pricing-option-activation-dates">Pricing option activation date options</see>
/// </summary>
public record ClientServiceWithActivationType
{
    /// <summary>
    /// Specifies how this pricing option is configured to activate.
    /// This value reflects the activation behavior defined in the Core system when the pricing option was created.
    /// Use this field to determine whether the ActiveDate represents the purchase date
    /// or a future date pending the client's first visit.
    /// Possible values:
    /// - OnFirstVisit: The pricing option activates on the client's first visit (check-in) after purchase.
    ///   The ActiveDate is set to the date of that first visit.
    ///   Until the client checks in, the ActiveDate may be null or set to a future/placeholder date.
    /// - OnPurchase: The pricing option activates immediately upon purchase.
    ///   The ActiveDate is set to the purchase date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivationType")]
    public ActivationType? ActivationType { get; init; }

    /// <summary>
    /// Indicates whether the site enforces activation date restrictions for booking.
    /// This value reflects the site-level setting "EnforceActivationDates" (also known as "Check Activation Dates")
    /// for the subscriber identified by SiteId.
    /// When integrating with booking workflows, use this field in conjunction with ActivationType
    /// to determine if a pricing option can be applied for a booking:
    /// - true: The site enforces activation dates. The client cannot use this pricing option to pay for
    ///   classes or appointments scheduled before the ActiveDate.
    /// - false: The site allows booking before activation. The client can use this pricing option to pay for
    ///   classes or appointments scheduled before the ActiveDate.
    ///   This is commonly used with "Activate on First Visit" pricing options to allow immediate booking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CannotPayForClassesBeforeActivation")]
    public bool? CannotPayForClassesBeforeActivation { get; init; }

    /// <summary>
    /// The date that this pricing option became active and could be used to pay for services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveDate")]
    public DateTimeOffset? ActiveDate { get; init; }

    /// <summary>
    /// The number of service sessions this pricing option contained when first purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// When <c>true</c>, there are service sessions remaining on the pricing option that can be used pay for the current session.&lt;br /&gt;
    /// When <c>false</c>, the client cannot use this pricing option to pay for other services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Current")]
    public bool? Current { get; init; }

    /// <summary>
    /// The date when the pricing option expires and can no longer be used to pay for services, even if unused service sessions remain on the option; expressed as UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The unique ID assigned to this pricing option, specific to when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The unique ID of this pricing option, not specific to any client's purchase of it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    /// <summary>
    /// The name of this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The date on which the client paid for this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentDate")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Program")]
    public Program? Program { get; init; }

    /// <summary>
    /// The number of service sessions remaining in the pricing option that can still be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remaining")]
    public int? Remaining { get; init; }

    /// <summary>
    /// The ID of the subscriber site associated with this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The action taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionVariantHxzhiv? Action { get; init; }

    /// <summary>
    /// The Client ID assigned to this pricing option, specific to when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientID")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Identification for purchased service is returned or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Returned")]
    public bool? Returned { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
