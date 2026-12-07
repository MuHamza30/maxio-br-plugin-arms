using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record ClientDocument
{
    /// <summary>
    /// The name of the file to be used on the client’s documents page when it is uploaded.
    /// </summary>
    [JsonPropertyName("FileName")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of file or file extension. Possible values are:
    /// * pdf
    /// * jpg
    /// * jpeg
    /// * tif
    /// * tiff
    /// * png
    /// * doc
    /// * docx
    /// * bmp
    /// * txt
    /// * rtf
    /// * xlsx
    /// * xls
    /// * gif
    /// * zip
    /// * ppt
    /// * pptx
    /// * mov
    /// </summary>
    [JsonPropertyName("MediaType")]
    public required string MediaType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Base64-encoded string representation of the file’s byte array.
    /// </summary>
    [JsonPropertyName("Buffer")]
    public required string Buffer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
