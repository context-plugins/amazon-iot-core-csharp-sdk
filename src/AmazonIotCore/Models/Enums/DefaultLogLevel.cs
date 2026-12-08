using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DefaultLogLevel>))]
public sealed class DefaultLogLevel : OpenStringEnum<DefaultLogLevel>
{
    private DefaultLogLevel(string value) : base(value)
    {
    }

    public static readonly DefaultLogLevel Info = new("INFO");

    public static readonly DefaultLogLevel Error = new("ERROR");

    public static readonly DefaultLogLevel Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onInfo,
        Func<TResult> onError,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Info => onInfo(),
            _ when this == Error => onError(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfo, Action onError, Action onDisabled, Action<string> otherwise)
    {
        if (this == Info) onInfo();
        else if (this == Error) onError();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
