using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the relation you want to specify when you attach a principal to a thing. The value defaults to NON_EXCLUSIVE_THING. EXCLUSIVE_THING - Attaches the specified principal to the specified thing, exclusively. The thing will be the only thing that’s attached to the principal. NON_EXCLUSIVE_THING - Attaches the specified principal to the specified thing. Multiple things can be attached to the principal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThingPrincipalType>))]
public sealed class ThingPrincipalType : OpenStringEnum<ThingPrincipalType>
{
    private ThingPrincipalType(string value) : base(value)
    {
    }

    public static readonly ThingPrincipalType ExclusiveThing = new("EXCLUSIVE_THING");

    public static readonly ThingPrincipalType NonExclusiveThing = new("NON_EXCLUSIVE_THING");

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
