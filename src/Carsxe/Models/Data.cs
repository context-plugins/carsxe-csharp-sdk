using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record Data
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("make")]
    public string? Make { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public string? Model { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model_year")]
    public string? ModelYear { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recall_count")]
    public int? RecallCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_recalls")]
    public bool? HasRecalls { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recalls")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Recalls
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Make.ValueEquals(other.Make)
            && Model.ValueEquals(other.Model)
            && ModelYear.ValueEquals(other.ModelYear)
            && RecallCount.ValueEquals(other.RecallCount)
            && HasRecalls.ValueEquals(other.HasRecalls)
            && Recalls.ValueEquals(other.Recalls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Make);
        hash.AddValue(Model);
        hash.AddValue(ModelYear);
        hash.AddValue(RecallCount);
        hash.AddValue(HasRecalls);
        hash.AddValue(Recalls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
