using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Request images of a given size. Defaults to all sizes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SizeGetVehicleImages>))]
public sealed class SizeGetVehicleImages : OpenStringEnum<SizeGetVehicleImages>
{
    private SizeGetVehicleImages(string value) : base(value)
    {
    }

    public static readonly SizeGetVehicleImages Small = new("Small");

    public static readonly SizeGetVehicleImages Medium = new("Medium");

    public static readonly SizeGetVehicleImages Large = new("Large");

    public static readonly SizeGetVehicleImages Wallpaper = new("Wallpaper");

    public static readonly SizeGetVehicleImages All = new("All");

    public TResult Match<TResult>(Func<TResult> onSmall,
        Func<TResult> onMedium,
        Func<TResult> onLarge,
        Func<TResult> onWallpaper,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Small => onSmall(),
            _ when this == Medium => onMedium(),
            _ when this == Large => onLarge(),
            _ when this == Wallpaper => onWallpaper(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmall,
        Action onMedium,
        Action onLarge,
        Action onWallpaper,
        Action onAll,
        Action<string> otherwise)
    {
        if (this == Small) onSmall();
        else if (this == Medium) onMedium();
        else if (this == Large) onLarge();
        else if (this == Wallpaper) onWallpaper();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
