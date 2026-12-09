using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

/// <summary>
/// Full vehicle specifications (only present when <c>decodeVIN=true</c>).
/// </summary>
public record SpecsResponse1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <summary>
    /// Echo of the input parameters specified by the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public IReadOnlyDictionary<string, JsonElement>? Input
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; init; }

    /// <summary>
    /// A map of specifications about the VIN (year, make, model, trim, style, type, size, category, made_in, doors, fuel_type, engine, transmission, drivetrain, dimensions, pricing and more).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, JsonElement>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Available color options based on the vehicle's year, make and model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("colors")]
    public IReadOnlyList<Color>? Colors { get; init; }

    /// <summary>
    /// Equipment details based on the vehicle's year, make and model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("equipment")]
    public IReadOnlyDictionary<string, JsonElement>? Equipment
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Standard vehicle warranties by type, miles and months.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warranties")]
    public IReadOnlyList<Warranty>? Warranties { get; init; }

    /// <summary>
    /// More information on the vehicle from the deep data search (present when <c>deepdata=1</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deepdata")]
    public IReadOnlyDictionary<string, JsonElement>? Deepdata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpecsResponse1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Input.ValueEquals(other.Input)
            && Timestamp.ValueEquals(other.Timestamp)
            && Attributes.ValueEquals(other.Attributes)
            && Colors.ValueEquals(other.Colors)
            && Equipment.ValueEquals(other.Equipment)
            && Warranties.ValueEquals(other.Warranties)
            && Deepdata.ValueEquals(other.Deepdata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Input);
        hash.AddValue(Timestamp);
        hash.AddValue(Attributes);
        hash.AddValue(Colors);
        hash.AddValue(Equipment);
        hash.AddValue(Warranties);
        hash.AddValue(Deepdata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
