using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Set to <c>1</c> to disable the International VIN decoding fallback and return an error instead of a potential partial response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisableIntVinDecodingGetVehicleSpecs>))]
public sealed class DisableIntVinDecodingGetVehicleSpecs : OpenStringEnum<DisableIntVinDecodingGetVehicleSpecs>
{
    private DisableIntVinDecodingGetVehicleSpecs(string value) : base(value)
    {
    }

    public static readonly DisableIntVinDecodingGetVehicleSpecs _1 = new("1");

    public TResult Match<TResult>(Func<TResult> on_1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1 => on_1(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1, Action<string> otherwise)
    {
        if (this == _1) on_1();
        else otherwise(Value);
    }
}
