using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Whether forward error correction is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Fec>))]
public sealed class Fec : OpenStringEnum<Fec>
{
    private Fec(string value) : base(value)
    {
    }

    public static readonly Fec Rose = new("ROSE");

    public static readonly Fec None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onRose, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rose => onRose(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onRose, Action onNone, Action<string> otherwise)
    {
        if (this == Rose) onRose();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
