using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget IoTSecuredTunnelingCloseTunnel = new("IoTSecuredTunneling.CloseTunnel");

    public TResult Match<TResult>(Func<TResult> onIoTSecuredTunnelingCloseTunnel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTSecuredTunnelingCloseTunnel => onIoTSecuredTunnelingCloseTunnel(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTSecuredTunnelingCloseTunnel, Action<string> otherwise)
    {
        if (this == IoTSecuredTunnelingCloseTunnel) onIoTSecuredTunnelingCloseTunnel();
        else otherwise(Value);
    }
}
