using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ThingPrincipalTypeListThingPrincipalsV2>))]
public sealed class ThingPrincipalTypeListThingPrincipalsV2 : OpenStringEnum<ThingPrincipalTypeListThingPrincipalsV2>
{
    private ThingPrincipalTypeListThingPrincipalsV2(string value) : base(value)
    {
    }

    public static readonly ThingPrincipalTypeListThingPrincipalsV2 ExclusiveThing = new("EXCLUSIVE_THING");

    public static readonly ThingPrincipalTypeListThingPrincipalsV2 NonExclusiveThing = new("NON_EXCLUSIVE_THING");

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
