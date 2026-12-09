using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record V1VinocrRequest
{
    /// <summary>
    /// URL to an image, or the base64 string of the image.
    /// </summary>
    [JsonPropertyName("image_url")]
    public required string ImageUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
