using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Request extra data. Set to <c>1</c> to use. Significantly slower than the regular request but retrieves additional data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeepdataGetVehicleSpecs>))]
public sealed class DeepdataGetVehicleSpecs : OpenStringEnum<DeepdataGetVehicleSpecs>
{
    private DeepdataGetVehicleSpecs(string value) : base(value)
    {
    }

    public static readonly DeepdataGetVehicleSpecs _1 = new("1");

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
