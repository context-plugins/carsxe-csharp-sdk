using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record V2MarketvalueResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uid")]
    public string? Uid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public IReadOnlyDictionary<string, JsonElement>? Input
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publish_date")]
    public string? PublishDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model_year")]
    public string? ModelYear { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("make")]
    public string? Make { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public string? Model { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("series")]
    public string? Series { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("style")]
    public string? Style { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("class_name")]
    public string? ClassName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whole_xclean")]
    public IReadOnlyDictionary<string, JsonElement>? WholeXclean
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whole_clean")]
    public IReadOnlyDictionary<string, JsonElement>? WholeClean
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whole_avg")]
    public IReadOnlyDictionary<string, JsonElement>? WholeAvg
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whole_rough")]
    public IReadOnlyDictionary<string, JsonElement>? WholeRough
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retail_xclean")]
    public IReadOnlyDictionary<string, JsonElement>? RetailXclean
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retail_clean")]
    public IReadOnlyDictionary<string, JsonElement>? RetailClean
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retail_avg")]
    public IReadOnlyDictionary<string, JsonElement>? RetailAvg
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retail_rough")]
    public IReadOnlyDictionary<string, JsonElement>? RetailRough
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2MarketvalueResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uid.ValueEquals(other.Uid)
            && Input.ValueEquals(other.Input)
            && PublishDate.ValueEquals(other.PublishDate)
            && State.ValueEquals(other.State)
            && Country.ValueEquals(other.Country)
            && ModelYear.ValueEquals(other.ModelYear)
            && Make.ValueEquals(other.Make)
            && Model.ValueEquals(other.Model)
            && Series.ValueEquals(other.Series)
            && Style.ValueEquals(other.Style)
            && ClassName.ValueEquals(other.ClassName)
            && WholeXclean.ValueEquals(other.WholeXclean)
            && WholeClean.ValueEquals(other.WholeClean)
            && WholeAvg.ValueEquals(other.WholeAvg)
            && WholeRough.ValueEquals(other.WholeRough)
            && RetailXclean.ValueEquals(other.RetailXclean)
            && RetailClean.ValueEquals(other.RetailClean)
            && RetailAvg.ValueEquals(other.RetailAvg)
            && RetailRough.ValueEquals(other.RetailRough)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uid);
        hash.AddValue(Input);
        hash.AddValue(PublishDate);
        hash.AddValue(State);
        hash.AddValue(Country);
        hash.AddValue(ModelYear);
        hash.AddValue(Make);
        hash.AddValue(Model);
        hash.AddValue(Series);
        hash.AddValue(Style);
        hash.AddValue(ClassName);
        hash.AddValue(WholeXclean);
        hash.AddValue(WholeClean);
        hash.AddValue(WholeAvg);
        hash.AddValue(WholeRough);
        hash.AddValue(RetailXclean);
        hash.AddValue(RetailClean);
        hash.AddValue(RetailAvg);
        hash.AddValue(RetailRough);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
