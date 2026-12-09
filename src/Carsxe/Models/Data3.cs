using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record Data3
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("job")]
    public IReadOnlyDictionary<string, JsonElement>? Job
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<Result>? Results { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data3? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Job.ValueEquals(other.Job)
            && Results.ValueEquals(other.Results)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Job);
        hash.AddValue(Results);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
