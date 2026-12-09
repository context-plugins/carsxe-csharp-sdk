using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record Result
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vin")]
    public string? Vin { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasRecalls")]
    public bool? HasRecalls { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recallCount")]
    public int? RecallCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recalls")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Recalls
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Vin.ValueEquals(other.Vin)
            && HasRecalls.ValueEquals(other.HasRecalls)
            && RecallCount.ValueEquals(other.RecallCount)
            && Recalls.ValueEquals(other.Recalls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Vin);
        hash.AddValue(HasRecalls);
        hash.AddValue(RecallCount);
        hash.AddValue(Recalls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
