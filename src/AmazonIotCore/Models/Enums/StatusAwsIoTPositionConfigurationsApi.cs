using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status indicating whether the solver is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTPositionConfigurationsApi>))]
public sealed class StatusAwsIoTPositionConfigurationsApi : OpenStringEnum<StatusAwsIoTPositionConfigurationsApi>
{
    private StatusAwsIoTPositionConfigurationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTPositionConfigurationsApi Enabled = new("Enabled");

    public static readonly StatusAwsIoTPositionConfigurationsApi Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
