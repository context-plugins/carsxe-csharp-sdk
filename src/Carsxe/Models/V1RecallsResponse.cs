using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record V1RecallsResponse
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

    /// <summary>
    /// Recall report for the VIN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public IReadOnlyDictionary<string, JsonElement>? Data
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1RecallsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Input.ValueEquals(other.Input)
            && Data.ValueEquals(other.Data)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Input);
        hash.AddValue(Data);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
