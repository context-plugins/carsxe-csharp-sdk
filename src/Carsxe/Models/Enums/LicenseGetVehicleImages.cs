using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Filter images by license type. Leave blank to return all images.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LicenseGetVehicleImages>))]
public sealed class LicenseGetVehicleImages : OpenStringEnum<LicenseGetVehicleImages>
{
    private LicenseGetVehicleImages(string value) : base(value)
    {
    }

    public static readonly LicenseGetVehicleImages Public = new("Public");

    public static readonly LicenseGetVehicleImages Share = new("Share");

    public static readonly LicenseGetVehicleImages ShareCommercially = new("ShareCommercially");

    public static readonly LicenseGetVehicleImages Modify = new("Modify");

    public static readonly LicenseGetVehicleImages ModifyCommercially = new("ModifyCommercially");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onShare,
        Func<TResult> onShareCommercially,
        Func<TResult> onModify,
        Func<TResult> onModifyCommercially,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Share => onShare(),
            _ when this == ShareCommercially => onShareCommercially(),
            _ when this == Modify => onModify(),
            _ when this == ModifyCommercially => onModifyCommercially(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic,
        Action onShare,
        Action onShareCommercially,
        Action onModify,
        Action onModifyCommercially,
        Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Share) onShare();
        else if (this == ShareCommercially) onShareCommercially();
        else if (this == Modify) onModify();
        else if (this == ModifyCommercially) onModifyCommercially();
        else otherwise(Value);
    }
}
