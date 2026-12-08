using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PartnerType>))]
public sealed class PartnerType : OpenStringEnum<PartnerType>
{
    private PartnerType(string value) : base(value)
    {
    }

    public static readonly PartnerType Sidewalk = new("Sidewalk");

    public TResult Match<TResult>(Func<TResult> onSidewalk, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sidewalk => onSidewalk(),
            _ => otherwise(Value)
        };

    public void Match(Action onSidewalk, Action<string> otherwise)
    {
        if (this == Sidewalk) onSidewalk();
        else otherwise(Value);
    }
}
