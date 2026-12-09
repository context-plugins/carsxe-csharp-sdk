using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record HistoryResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vin")]
    public string? Vin { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("junkAndSalvageInformation")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? JunkAndSalvageInformation
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insuranceInformation")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? InsuranceInformation
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brandsRecordCount")]
    public double? BrandsRecordCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brandsInformation")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? BrandsInformation
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vinChanged")]
    public bool? VinChanged { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentTitleInformation")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? CurrentTitleInformation
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historyInformation")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? HistoryInformation
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HistoryResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Vin.ValueEquals(other.Vin)
            && JunkAndSalvageInformation.ValueEquals(other.JunkAndSalvageInformation)
            && InsuranceInformation.ValueEquals(other.InsuranceInformation)
            && BrandsRecordCount.ValueEquals(other.BrandsRecordCount)
            && BrandsInformation.ValueEquals(other.BrandsInformation)
            && VinChanged.ValueEquals(other.VinChanged)
            && CurrentTitleInformation.ValueEquals(other.CurrentTitleInformation)
            && HistoryInformation.ValueEquals(other.HistoryInformation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Vin);
        hash.AddValue(JunkAndSalvageInformation);
        hash.AddValue(InsuranceInformation);
        hash.AddValue(BrandsRecordCount);
        hash.AddValue(BrandsInformation);
        hash.AddValue(VinChanged);
        hash.AddValue(CurrentTitleInformation);
        hash.AddValue(HistoryInformation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
