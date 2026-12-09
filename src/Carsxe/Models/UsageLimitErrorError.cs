using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record UsageLimitErrorError
{
    [JsonPropertyName("success")]
    public string Success { get; } = "False";

    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public Usage? Usage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
