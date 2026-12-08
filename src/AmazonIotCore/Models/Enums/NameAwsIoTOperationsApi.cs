using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The name of the dimension.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAwsIoTOperationsApi>))]
public sealed class NameAwsIoTOperationsApi : OpenStringEnum<NameAwsIoTOperationsApi>
{
    private NameAwsIoTOperationsApi(string value) : base(value)
    {
    }

    public static readonly NameAwsIoTOperationsApi DeviceId = new("DeviceId");

    public static readonly NameAwsIoTOperationsApi GatewayId = new("GatewayId");

    public TResult Match<TResult>(Func<TResult> onDeviceId,
        Func<TResult> onGatewayId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeviceId => onDeviceId(),
            _ when this == GatewayId => onGatewayId(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeviceId, Action onGatewayId, Action<string> otherwise)
    {
        if (this == DeviceId) onDeviceId();
        else if (this == GatewayId) onGatewayId();
        else otherwise(Value);
    }
}
