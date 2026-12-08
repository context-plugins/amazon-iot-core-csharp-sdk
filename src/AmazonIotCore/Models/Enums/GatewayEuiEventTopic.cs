using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Denotes whether the gateway EUI connection status event topic is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GatewayEuiEventTopic>))]
public sealed class GatewayEuiEventTopic : OpenStringEnum<GatewayEuiEventTopic>
{
    private GatewayEuiEventTopic(string value) : base(value)
    {
    }

    public static readonly GatewayEuiEventTopic Enabled = new("Enabled");

    public static readonly GatewayEuiEventTopic Disabled = new("Disabled");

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
