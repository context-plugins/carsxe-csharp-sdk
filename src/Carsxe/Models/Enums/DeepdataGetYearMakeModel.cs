using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// Return all trim options available for the year, make and model. Set to <c>1</c> to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeepdataGetYearMakeModel>))]
public sealed class DeepdataGetYearMakeModel : OpenStringEnum<DeepdataGetYearMakeModel>
{
    private DeepdataGetYearMakeModel(string value) : base(value)
    {
    }

    public static readonly DeepdataGetYearMakeModel _1 = new("1");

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
