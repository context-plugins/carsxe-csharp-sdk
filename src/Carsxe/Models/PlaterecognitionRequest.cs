using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record PlaterecognitionRequest
{
    /// <summary>
    /// URL to an image of a vehicle's license plate.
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
