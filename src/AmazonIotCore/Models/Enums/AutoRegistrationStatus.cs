using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Whether the CA certificate configured for auto registration of device certificates. Valid values are "ENABLE" and "DISABLE"
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRegistrationStatus>))]
public sealed class AutoRegistrationStatus : OpenStringEnum<AutoRegistrationStatus>
{
    private AutoRegistrationStatus(string value) : base(value)
    {
    }

    public static readonly AutoRegistrationStatus Enable = new("ENABLE");

    public static readonly AutoRegistrationStatus Disable = new("DISABLE");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
