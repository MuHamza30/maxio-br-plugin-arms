using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record SendAutoEmailRequest
{
    /// <summary>
    /// The ID of the client email will be sent to.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the email that will be sent to a client.
    /// Possible values are:
    /// * BusinessWelcomeEmail
    /// * ConsumerWelcomeEmail
    /// </summary>
    [JsonPropertyName("EmailType")]
    public required string EmailType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
