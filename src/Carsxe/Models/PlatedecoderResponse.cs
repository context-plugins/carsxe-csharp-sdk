using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record PlatedecoderResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public IReadOnlyDictionary<string, JsonElement>? Input
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vin")]
    public string? Vin { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlatedecoderResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Input.ValueEquals(other.Input)
            && Vin.ValueEquals(other.Vin)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Input);
        hash.AddValue(Vin);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
