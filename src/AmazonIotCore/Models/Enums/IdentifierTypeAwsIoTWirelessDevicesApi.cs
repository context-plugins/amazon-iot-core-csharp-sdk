using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdentifierTypeAwsIoTWirelessDevicesApi>))]
public sealed class IdentifierTypeAwsIoTWirelessDevicesApi : OpenStringEnum<IdentifierTypeAwsIoTWirelessDevicesApi>
{
    private IdentifierTypeAwsIoTWirelessDevicesApi(string value) : base(value)
    {
    }

    public static readonly IdentifierTypeAwsIoTWirelessDevicesApi WirelessDeviceId = new("WirelessDeviceId");

    public static readonly IdentifierTypeAwsIoTWirelessDevicesApi DevEui = new("DevEui");

    public static readonly IdentifierTypeAwsIoTWirelessDevicesApi ThingName = new("ThingName");

    public static readonly IdentifierTypeAwsIoTWirelessDevicesApi SidewalkManufacturingSn = new(
        "SidewalkManufacturingSn");

    public TResult Match<TResult>(Func<TResult> onWirelessDeviceId,
        Func<TResult> onDevEui,
        Func<TResult> onThingName,
        Func<TResult> onSidewalkManufacturingSn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WirelessDeviceId => onWirelessDeviceId(),
            _ when this == DevEui => onDevEui(),
            _ when this == ThingName => onThingName(),
            _ when this == SidewalkManufacturingSn => onSidewalkManufacturingSn(),
            _ => otherwise(Value)
        };

    public void Match(Action onWirelessDeviceId,
        Action onDevEui,
        Action onThingName,
        Action onSidewalkManufacturingSn,
        Action<string> otherwise)
    {
        if (this == WirelessDeviceId) onWirelessDeviceId();
        else if (this == DevEui) onDevEui();
        else if (this == ThingName) onThingName();
        else if (this == SidewalkManufacturingSn) onSidewalkManufacturingSn();
        else otherwise(Value);
    }
}
