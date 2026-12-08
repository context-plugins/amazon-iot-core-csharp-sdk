using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The default log level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultLogLevelAwsIoTOperationsApi>))]
public sealed class DefaultLogLevelAwsIoTOperationsApi : OpenStringEnum<DefaultLogLevelAwsIoTOperationsApi>
{
    private DefaultLogLevelAwsIoTOperationsApi(string value) : base(value)
    {
    }

    public static readonly DefaultLogLevelAwsIoTOperationsApi Debug = new("DEBUG");

    public static readonly DefaultLogLevelAwsIoTOperationsApi Info = new("INFO");

    public static readonly DefaultLogLevelAwsIoTOperationsApi Error = new("ERROR");

    public static readonly DefaultLogLevelAwsIoTOperationsApi Warn = new("WARN");

    public static readonly DefaultLogLevelAwsIoTOperationsApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onDebug,
        Func<TResult> onInfo,
        Func<TResult> onError,
        Func<TResult> onWarn,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Debug => onDebug(),
            _ when this == Info => onInfo(),
            _ when this == Error => onError(),
            _ when this == Warn => onWarn(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDebug,
        Action onInfo,
        Action onError,
        Action onWarn,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Debug) onDebug();
        else if (this == Info) onInfo();
        else if (this == Error) onError();
        else if (this == Warn) onWarn();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
