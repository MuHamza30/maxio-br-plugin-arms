using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UploadClientPhotoRequest
{
    /// <summary>
    /// A Base64-encoded string representation of the image’s byte array.
    /// </summary>
    [JsonPropertyName("Bytes")]
    public required string Bytes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The RSSID of the client for whom the photo is to be uploaded.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
