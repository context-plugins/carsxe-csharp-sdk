using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Request images of the interior, exterior or engine. Can only be used in conjunction with year, make, model and trim query params.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhotoTypeGetVehicleImages>))]
public sealed class PhotoTypeGetVehicleImages : OpenStringEnum<PhotoTypeGetVehicleImages>
{
    private PhotoTypeGetVehicleImages(string value) : base(value)
    {
    }

    public static readonly PhotoTypeGetVehicleImages Interior = new("interior");

    public static readonly PhotoTypeGetVehicleImages Exterior = new("exterior");

    public static readonly PhotoTypeGetVehicleImages Engine = new("engine");

    public TResult Match<TResult>(Func<TResult> onInterior,
        Func<TResult> onExterior,
        Func<TResult> onEngine,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interior => onInterior(),
            _ when this == Exterior => onExterior(),
            _ when this == Engine => onEngine(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterior, Action onExterior, Action onEngine, Action<string> otherwise)
    {
        if (this == Interior) onInterior();
        else if (this == Exterior) onExterior();
        else if (this == Engine) onEngine();
        else otherwise(Value);
    }
}
