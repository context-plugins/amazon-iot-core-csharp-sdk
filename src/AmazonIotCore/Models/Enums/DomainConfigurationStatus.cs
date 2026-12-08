using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// A Boolean value that specifies the current state of the domain configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainConfigurationStatus>))]
public sealed class DomainConfigurationStatus : OpenStringEnum<DomainConfigurationStatus>
{
    private DomainConfigurationStatus(string value) : base(value)
    {
    }

    public static readonly DomainConfigurationStatus Enabled = new("ENABLED");

    public static readonly DomainConfigurationStatus Disabled = new("DISABLED");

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
