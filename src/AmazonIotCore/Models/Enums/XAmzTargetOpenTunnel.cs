using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetOpenTunnel>))]
public sealed class XAmzTargetOpenTunnel : OpenStringEnum<XAmzTargetOpenTunnel>
{
    private XAmzTargetOpenTunnel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetOpenTunnel IoTSecuredTunnelingOpenTunnel = new("IoTSecuredTunneling.OpenTunnel");

    public TResult Match<TResult>(Func<TResult> onIoTSecuredTunnelingOpenTunnel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTSecuredTunnelingOpenTunnel => onIoTSecuredTunnelingOpenTunnel(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTSecuredTunnelingOpenTunnel, Action<string> otherwise)
    {
        if (this == IoTSecuredTunnelingOpenTunnel) onIoTSecuredTunnelingOpenTunnel();
        else otherwise(Value);
    }
}
