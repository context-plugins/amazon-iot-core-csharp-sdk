using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WirelessDeviceType>))]
public sealed class WirelessDeviceType : OpenStringEnum<WirelessDeviceType>
{
    private WirelessDeviceType(string value) : base(value)
    {
    }

    public static readonly WirelessDeviceType Sidewalk = new("Sidewalk");

    public static readonly WirelessDeviceType LoRaWan = new("LoRaWAN");

    public TResult Match<TResult>(Func<TResult> onSidewalk, Func<TResult> onLoRaWan, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sidewalk => onSidewalk(),
            _ when this == LoRaWan => onLoRaWan(),
            _ => otherwise(Value)
        };

    public void Match(Action onSidewalk, Action onLoRaWan, Action<string> otherwise)
    {
        if (this == Sidewalk) onSidewalk();
        else if (this == LoRaWan) onLoRaWan();
        else otherwise(Value);
    }
}
