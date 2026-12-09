using System;
using System.Text.Json.Serialization;
using Carsxe.Core.Enum;

namespace Carsxe.Models.Enums;

/// <summary>
/// The format of the response. One of <c>json</c> or <c>xml</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatVariantJgsrfi>))]
public sealed class FormatVariantJgsrfi : OpenStringEnum<FormatVariantJgsrfi>
{
    private FormatVariantJgsrfi(string value) : base(value)
    {
    }

    public static readonly FormatVariantJgsrfi Json = new("json");

    public static readonly FormatVariantJgsrfi Xml = new("xml");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onXml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Xml => onXml(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onXml, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Xml) onXml();
        else otherwise(Value);
    }
}
