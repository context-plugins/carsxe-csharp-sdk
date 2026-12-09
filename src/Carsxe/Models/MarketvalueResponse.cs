using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carsxe.Core.Extensions;
using Carsxe.Core.Models;

namespace Carsxe.Models;

public record MarketvalueResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vin")]
    public string? Vin { get; init; }

    /// <summary>
    /// Retail price of the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retail")]
    public string? Retail { get; init; }

    /// <summary>
    /// The trade in price of the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tradeIn")]
    public string? TradeIn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roughTradeIn")]
    public string? RoughTradeIn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("averageTradeIn")]
    public string? AverageTradeIn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loanValue")]
    public string? LoanValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("msrp")]
    public string? Msrp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tradeInValues")]
    public IReadOnlyList<TradeInValue>? TradeInValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auctionValues")]
    public IReadOnlyDictionary<string, JsonElement>? AuctionValues
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MarketvalueResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Vin.ValueEquals(other.Vin)
            && Retail.ValueEquals(other.Retail)
            && TradeIn.ValueEquals(other.TradeIn)
            && RoughTradeIn.ValueEquals(other.RoughTradeIn)
            && AverageTradeIn.ValueEquals(other.AverageTradeIn)
            && LoanValue.ValueEquals(other.LoanValue)
            && Msrp.ValueEquals(other.Msrp)
            && TradeInValues.ValueEquals(other.TradeInValues)
            && AuctionValues.ValueEquals(other.AuctionValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Vin);
        hash.AddValue(Retail);
        hash.AddValue(TradeIn);
        hash.AddValue(RoughTradeIn);
        hash.AddValue(AverageTradeIn);
        hash.AddValue(LoanValue);
        hash.AddValue(Msrp);
        hash.AddValue(TradeInValues);
        hash.AddValue(AuctionValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
