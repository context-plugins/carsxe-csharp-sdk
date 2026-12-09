using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Return exactly this array when required filters are present. If omitted, the response is inferred automatically from <c>make</c>/<c>model</c>/<c>year</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionGetYearMakeModelOptions>))]
public sealed class DimensionGetYearMakeModelOptions : OpenStringEnum<DimensionGetYearMakeModelOptions>
{
    private DimensionGetYearMakeModelOptions(string value) : base(value)
    {
    }

    public static readonly DimensionGetYearMakeModelOptions Years = new("years");

    public static readonly DimensionGetYearMakeModelOptions Makes = new("makes");

    public static readonly DimensionGetYearMakeModelOptions Models = new("models");

    public static readonly DimensionGetYearMakeModelOptions Trims = new("trims");

    public static readonly DimensionGetYearMakeModelOptions Variants = new("variants");

    public TResult Match<TResult>(Func<TResult> onYears,
        Func<TResult> onMakes,
        Func<TResult> onModels,
        Func<TResult> onTrims,
        Func<TResult> onVariants,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Years => onYears(),
            _ when this == Makes => onMakes(),
            _ when this == Models => onModels(),
            _ when this == Trims => onTrims(),
            _ when this == Variants => onVariants(),
            _ => otherwise(Value)
        };

    public void Match(Action onYears,
        Action onMakes,
        Action onModels,
        Action onTrims,
        Action onVariants,
        Action<string> otherwise)
    {
        if (this == Years) onYears();
        else if (this == Makes) onMakes();
        else if (this == Models) onModels();
        else if (this == Trims) onTrims();
        else if (this == Variants) onVariants();
        else otherwise(Value);
    }
}
