using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Thing indexing mode. Valid values are: REGISTRY – Your thing index contains registry data only. REGISTRY_AND_SHADOW - Your thing index contains registry and shadow data. OFF - Thing indexing is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThingIndexingMode>))]
public sealed class ThingIndexingMode : OpenStringEnum<ThingIndexingMode>
{
    private ThingIndexingMode(string value) : base(value)
    {
    }

    public static readonly ThingIndexingMode Off = new("OFF");

    public static readonly ThingIndexingMode Registry = new("REGISTRY");

    public static readonly ThingIndexingMode RegistryAndShadow = new("REGISTRY_AND_SHADOW");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onRegistry,
        Func<TResult> onRegistryAndShadow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Registry => onRegistry(),
            _ when this == RegistryAndShadow => onRegistryAndShadow(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onRegistry, Action onRegistryAndShadow, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Registry) onRegistry();
        else if (this == RegistryAndShadow) onRegistryAndShadow();
        else otherwise(Value);
    }
}
