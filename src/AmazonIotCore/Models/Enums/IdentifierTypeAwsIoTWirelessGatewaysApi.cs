using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdentifierTypeAwsIoTWirelessGatewaysApi>))]
public sealed class IdentifierTypeAwsIoTWirelessGatewaysApi : OpenStringEnum<IdentifierTypeAwsIoTWirelessGatewaysApi>
{
    private IdentifierTypeAwsIoTWirelessGatewaysApi(string value) : base(value)
    {
    }

    public static readonly IdentifierTypeAwsIoTWirelessGatewaysApi GatewayEui = new("GatewayEui");

    public static readonly IdentifierTypeAwsIoTWirelessGatewaysApi WirelessGatewayId = new("WirelessGatewayId");

    public static readonly IdentifierTypeAwsIoTWirelessGatewaysApi ThingName = new("ThingName");

    public TResult Match<TResult>(Func<TResult> onGatewayEui,
        Func<TResult> onWirelessGatewayId,
        Func<TResult> onThingName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GatewayEui => onGatewayEui(),
            _ when this == WirelessGatewayId => onWirelessGatewayId(),
            _ when this == ThingName => onThingName(),
            _ => otherwise(Value)
        };

    public void Match(Action onGatewayEui, Action onWirelessGatewayId, Action onThingName, Action<string> otherwise)
    {
        if (this == GatewayEui) onGatewayEui();
        else if (this == WirelessGatewayId) onWirelessGatewayId();
        else if (this == ThingName) onThingName();
        else otherwise(Value);
    }
}
