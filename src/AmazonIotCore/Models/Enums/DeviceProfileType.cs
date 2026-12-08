using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DeviceProfileType>))]
public sealed class DeviceProfileType : OpenStringEnum<DeviceProfileType>
{
    private DeviceProfileType(string value) : base(value)
    {
    }

    public static readonly DeviceProfileType Sidewalk = new("Sidewalk");

    public static readonly DeviceProfileType LoRaWan = new("LoRaWAN");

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
