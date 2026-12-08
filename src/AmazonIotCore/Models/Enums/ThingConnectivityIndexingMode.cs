using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Thing connectivity indexing mode. Valid values are: STATUS – Your thing index contains connectivity status. To enable thing connectivity indexing, thingIndexMode must not be set to OFF. OFF - Thing connectivity status indexing is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThingConnectivityIndexingMode>))]
public sealed class ThingConnectivityIndexingMode : OpenStringEnum<ThingConnectivityIndexingMode>
{
    private ThingConnectivityIndexingMode(string value) : base(value)
    {
    }

    public static readonly ThingConnectivityIndexingMode Off = new("OFF");

    public static readonly ThingConnectivityIndexingMode Status = new("STATUS");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Status => onStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onStatus, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Status) onStatus();
        else otherwise(Value);
    }
}
