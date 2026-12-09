using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// The overall condition of the vehicle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionGetMarketValueV2>))]
public sealed class ConditionGetMarketValueV2 : OpenStringEnum<ConditionGetMarketValueV2>
{
    private ConditionGetMarketValueV2(string value) : base(value)
    {
    }

    public static readonly ConditionGetMarketValueV2 Excellent = new("excellent");

    public static readonly ConditionGetMarketValueV2 Clean = new("clean");

    public static readonly ConditionGetMarketValueV2 Average = new("average");

    public static readonly ConditionGetMarketValueV2 Rough = new("rough");

    public TResult Match<TResult>(Func<TResult> onExcellent,
        Func<TResult> onClean,
        Func<TResult> onAverage,
        Func<TResult> onRough,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Excellent => onExcellent(),
            _ when this == Clean => onClean(),
            _ when this == Average => onAverage(),
            _ when this == Rough => onRough(),
            _ => otherwise(Value)
        };

    public void Match(Action onExcellent, Action onClean, Action onAverage, Action onRough, Action<string> otherwise)
    {
        if (this == Excellent) onExcellent();
        else if (this == Clean) onClean();
        else if (this == Average) onAverage();
        else if (this == Rough) onRough();
        else otherwise(Value);
    }
}
