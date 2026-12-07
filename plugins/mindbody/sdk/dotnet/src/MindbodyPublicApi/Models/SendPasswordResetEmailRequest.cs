using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request to send a password reset email to a user
/// </summary>
public record SendPasswordResetEmailRequest
{
    /// <summary>
    /// The user’s email address. The software uses this parameter as the username.
    /// </summary>
    [JsonPropertyName("UserEmail")]
    public required string UserEmail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user’s first name. The software uses this parameter to verify the user.
    /// </summary>
    [JsonPropertyName("UserFirstName")]
    public required string UserFirstName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user’s last name. The software uses this parameter to verify the user.
    /// </summary>
    [JsonPropertyName("UserLastName")]
    public required string UserLastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
