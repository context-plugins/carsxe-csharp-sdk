using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// The angle to show the car in.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AngleGetVehicleImages>))]
public sealed class AngleGetVehicleImages : OpenStringEnum<AngleGetVehicleImages>
{
    private AngleGetVehicleImages(string value) : base(value)
    {
    }

    public static readonly AngleGetVehicleImages Front = new("front");

    public static readonly AngleGetVehicleImages Side = new("side");

    public static readonly AngleGetVehicleImages Back = new("back");

    public TResult Match<TResult>(Func<TResult> onFront,
        Func<TResult> onSide,
        Func<TResult> onBack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Front => onFront(),
            _ when this == Side => onSide(),
            _ when this == Back => onBack(),
            _ => otherwise(Value)
        };

    public void Match(Action onFront, Action onSide, Action onBack, Action<string> otherwise)
    {
        if (this == Front) onFront();
        else if (this == Side) onSide();
        else if (this == Back) onBack();
        else otherwise(Value);
    }
}
