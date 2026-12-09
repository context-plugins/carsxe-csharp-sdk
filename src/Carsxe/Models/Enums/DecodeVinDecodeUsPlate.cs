using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Set to <c>true</c> or <c>1</c> to decode the resolved VIN and include a <c>vehicle_specs</c> object in the response (identical in shape to the Specifications endpoint response).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DecodeVinDecodeUsPlate>))]
public sealed class DecodeVinDecodeUsPlate : OpenStringEnum<DecodeVinDecodeUsPlate>
{
    private DecodeVinDecodeUsPlate(string value) : base(value)
    {
    }

    public static readonly DecodeVinDecodeUsPlate True = new("true");

    public static readonly DecodeVinDecodeUsPlate _1 = new("1");

    public TResult Match<TResult>(Func<TResult> onTrue, Func<TResult> on_1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == _1 => on_1(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action on_1, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == _1) on_1();
        else otherwise(Value);
    }
}
