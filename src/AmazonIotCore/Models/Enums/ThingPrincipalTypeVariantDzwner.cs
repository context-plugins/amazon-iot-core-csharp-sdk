using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ThingPrincipalTypeVariantDzwner>))]
public sealed class ThingPrincipalTypeVariantDzwner : OpenStringEnum<ThingPrincipalTypeVariantDzwner>
{
    private ThingPrincipalTypeVariantDzwner(string value) : base(value)
    {
    }

    public static readonly ThingPrincipalTypeVariantDzwner ExclusiveThing = new("EXCLUSIVE_THING");

    public static readonly ThingPrincipalTypeVariantDzwner NonExclusiveThing = new("NON_EXCLUSIVE_THING");

    public TResult Match<TResult>(Func<TResult> onExclusiveThing,
        Func<TResult> onNonExclusiveThing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExclusiveThing => onExclusiveThing(),
            _ when this == NonExclusiveThing => onNonExclusiveThing(),
            _ => otherwise(Value)
        };

    public void Match(Action onExclusiveThing, Action onNonExclusiveThing, Action<string> otherwise)
    {
        if (this == ExclusiveThing) onExclusiveThing();
        else if (this == NonExclusiveThing) onNonExclusiveThing();
        else otherwise(Value);
    }
}
