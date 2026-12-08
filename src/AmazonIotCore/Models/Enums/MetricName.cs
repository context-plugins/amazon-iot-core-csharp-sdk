using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The name of the summary metric query result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricName>))]
public sealed class MetricName : OpenStringEnum<MetricName>
{
    private MetricName(string value) : base(value)
    {
    }

    public static readonly MetricName DeviceRssi = new("DeviceRSSI");

    public static readonly MetricName DeviceSnr = new("DeviceSNR");

    public static readonly MetricName DeviceRoamingRssi = new("DeviceRoamingRSSI");

    public static readonly MetricName DeviceRoamingSnr = new("DeviceRoamingSNR");

    public static readonly MetricName DeviceUplinkCount = new("DeviceUplinkCount");

    public static readonly MetricName DeviceDownlinkCount = new("DeviceDownlinkCount");

    public static readonly MetricName DeviceUplinkLostCount = new("DeviceUplinkLostCount");

    public static readonly MetricName DeviceUplinkLostRate = new("DeviceUplinkLostRate");

    public static readonly MetricName DeviceJoinRequestCount = new("DeviceJoinRequestCount");

    public static readonly MetricName DeviceJoinAcceptCount = new("DeviceJoinAcceptCount");

    public static readonly MetricName DeviceRoamingUplinkCount = new("DeviceRoamingUplinkCount");

    public static readonly MetricName DeviceRoamingDownlinkCount = new("DeviceRoamingDownlinkCount");

    public static readonly MetricName GatewayUpTime = new("GatewayUpTime");

    public static readonly MetricName GatewayDownTime = new("GatewayDownTime");

    public static readonly MetricName GatewayRssi = new("GatewayRSSI");

    public static readonly MetricName GatewaySnr = new("GatewaySNR");

    public static readonly MetricName GatewayUplinkCount = new("GatewayUplinkCount");

    public static readonly MetricName GatewayDownlinkCount = new("GatewayDownlinkCount");

    public static readonly MetricName GatewayJoinRequestCount = new("GatewayJoinRequestCount");

    public static readonly MetricName GatewayJoinAcceptCount = new("GatewayJoinAcceptCount");

    public static readonly MetricName AwsAccountUplinkCount = new("AwsAccountUplinkCount");

    public static readonly MetricName AwsAccountDownlinkCount = new("AwsAccountDownlinkCount");

    public static readonly MetricName AwsAccountUplinkLostCount = new("AwsAccountUplinkLostCount");

    public static readonly MetricName AwsAccountUplinkLostRate = new("AwsAccountUplinkLostRate");

    public static readonly MetricName AwsAccountJoinRequestCount = new("AwsAccountJoinRequestCount");

    public static readonly MetricName AwsAccountJoinAcceptCount = new("AwsAccountJoinAcceptCount");

    public static readonly MetricName AwsAccountRoamingUplinkCount = new("AwsAccountRoamingUplinkCount");

    public static readonly MetricName AwsAccountRoamingDownlinkCount = new("AwsAccountRoamingDownlinkCount");

    public static readonly MetricName AwsAccountDeviceCount = new("AwsAccountDeviceCount");

    public static readonly MetricName AwsAccountGatewayCount = new("AwsAccountGatewayCount");

    public static readonly MetricName AwsAccountActiveDeviceCount = new("AwsAccountActiveDeviceCount");

    public static readonly MetricName AwsAccountActiveGatewayCount = new("AwsAccountActiveGatewayCount");

    public TResult Match<TResult>(Func<TResult> onDeviceRssi,
        Func<TResult> onDeviceSnr,
        Func<TResult> onDeviceRoamingRssi,
        Func<TResult> onDeviceRoamingSnr,
        Func<TResult> onDeviceUplinkCount,
        Func<TResult> onDeviceDownlinkCount,
        Func<TResult> onDeviceUplinkLostCount,
        Func<TResult> onDeviceUplinkLostRate,
        Func<TResult> onDeviceJoinRequestCount,
        Func<TResult> onDeviceJoinAcceptCount,
        Func<TResult> onDeviceRoamingUplinkCount,
        Func<TResult> onDeviceRoamingDownlinkCount,
        Func<TResult> onGatewayUpTime,
        Func<TResult> onGatewayDownTime,
        Func<TResult> onGatewayRssi,
        Func<TResult> onGatewaySnr,
        Func<TResult> onGatewayUplinkCount,
        Func<TResult> onGatewayDownlinkCount,
        Func<TResult> onGatewayJoinRequestCount,
        Func<TResult> onGatewayJoinAcceptCount,
        Func<TResult> onAwsAccountUplinkCount,
        Func<TResult> onAwsAccountDownlinkCount,
        Func<TResult> onAwsAccountUplinkLostCount,
        Func<TResult> onAwsAccountUplinkLostRate,
        Func<TResult> onAwsAccountJoinRequestCount,
        Func<TResult> onAwsAccountJoinAcceptCount,
        Func<TResult> onAwsAccountRoamingUplinkCount,
        Func<TResult> onAwsAccountRoamingDownlinkCount,
        Func<TResult> onAwsAccountDeviceCount,
        Func<TResult> onAwsAccountGatewayCount,
        Func<TResult> onAwsAccountActiveDeviceCount,
        Func<TResult> onAwsAccountActiveGatewayCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeviceRssi => onDeviceRssi(),
            _ when this == DeviceSnr => onDeviceSnr(),
            _ when this == DeviceRoamingRssi => onDeviceRoamingRssi(),
            _ when this == DeviceRoamingSnr => onDeviceRoamingSnr(),
            _ when this == DeviceUplinkCount => onDeviceUplinkCount(),
            _ when this == DeviceDownlinkCount => onDeviceDownlinkCount(),
            _ when this == DeviceUplinkLostCount => onDeviceUplinkLostCount(),
            _ when this == DeviceUplinkLostRate => onDeviceUplinkLostRate(),
            _ when this == DeviceJoinRequestCount => onDeviceJoinRequestCount(),
            _ when this == DeviceJoinAcceptCount => onDeviceJoinAcceptCount(),
            _ when this == DeviceRoamingUplinkCount => onDeviceRoamingUplinkCount(),
            _ when this == DeviceRoamingDownlinkCount => onDeviceRoamingDownlinkCount(),
            _ when this == GatewayUpTime => onGatewayUpTime(),
            _ when this == GatewayDownTime => onGatewayDownTime(),
            _ when this == GatewayRssi => onGatewayRssi(),
            _ when this == GatewaySnr => onGatewaySnr(),
            _ when this == GatewayUplinkCount => onGatewayUplinkCount(),
            _ when this == GatewayDownlinkCount => onGatewayDownlinkCount(),
            _ when this == GatewayJoinRequestCount => onGatewayJoinRequestCount(),
            _ when this == GatewayJoinAcceptCount => onGatewayJoinAcceptCount(),
            _ when this == AwsAccountUplinkCount => onAwsAccountUplinkCount(),
            _ when this == AwsAccountDownlinkCount => onAwsAccountDownlinkCount(),
            _ when this == AwsAccountUplinkLostCount => onAwsAccountUplinkLostCount(),
            _ when this == AwsAccountUplinkLostRate => onAwsAccountUplinkLostRate(),
            _ when this == AwsAccountJoinRequestCount => onAwsAccountJoinRequestCount(),
            _ when this == AwsAccountJoinAcceptCount => onAwsAccountJoinAcceptCount(),
            _ when this == AwsAccountRoamingUplinkCount => onAwsAccountRoamingUplinkCount(),
            _ when this == AwsAccountRoamingDownlinkCount => onAwsAccountRoamingDownlinkCount(),
            _ when this == AwsAccountDeviceCount => onAwsAccountDeviceCount(),
            _ when this == AwsAccountGatewayCount => onAwsAccountGatewayCount(),
            _ when this == AwsAccountActiveDeviceCount => onAwsAccountActiveDeviceCount(),
            _ when this == AwsAccountActiveGatewayCount => onAwsAccountActiveGatewayCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeviceRssi,
        Action onDeviceSnr,
        Action onDeviceRoamingRssi,
        Action onDeviceRoamingSnr,
        Action onDeviceUplinkCount,
        Action onDeviceDownlinkCount,
        Action onDeviceUplinkLostCount,
        Action onDeviceUplinkLostRate,
        Action onDeviceJoinRequestCount,
        Action onDeviceJoinAcceptCount,
        Action onDeviceRoamingUplinkCount,
        Action onDeviceRoamingDownlinkCount,
        Action onGatewayUpTime,
        Action onGatewayDownTime,
        Action onGatewayRssi,
        Action onGatewaySnr,
        Action onGatewayUplinkCount,
        Action onGatewayDownlinkCount,
        Action onGatewayJoinRequestCount,
        Action onGatewayJoinAcceptCount,
        Action onAwsAccountUplinkCount,
        Action onAwsAccountDownlinkCount,
        Action onAwsAccountUplinkLostCount,
        Action onAwsAccountUplinkLostRate,
        Action onAwsAccountJoinRequestCount,
        Action onAwsAccountJoinAcceptCount,
        Action onAwsAccountRoamingUplinkCount,
        Action onAwsAccountRoamingDownlinkCount,
        Action onAwsAccountDeviceCount,
        Action onAwsAccountGatewayCount,
        Action onAwsAccountActiveDeviceCount,
        Action onAwsAccountActiveGatewayCount,
        Action<string> otherwise)
    {
        if (this == DeviceRssi) onDeviceRssi();
        else if (this == DeviceSnr) onDeviceSnr();
        else if (this == DeviceRoamingRssi) onDeviceRoamingRssi();
        else if (this == DeviceRoamingSnr) onDeviceRoamingSnr();
        else if (this == DeviceUplinkCount) onDeviceUplinkCount();
        else if (this == DeviceDownlinkCount) onDeviceDownlinkCount();
        else if (this == DeviceUplinkLostCount) onDeviceUplinkLostCount();
        else if (this == DeviceUplinkLostRate) onDeviceUplinkLostRate();
        else if (this == DeviceJoinRequestCount) onDeviceJoinRequestCount();
        else if (this == DeviceJoinAcceptCount) onDeviceJoinAcceptCount();
        else if (this == DeviceRoamingUplinkCount) onDeviceRoamingUplinkCount();
        else if (this == DeviceRoamingDownlinkCount) onDeviceRoamingDownlinkCount();
        else if (this == GatewayUpTime) onGatewayUpTime();
        else if (this == GatewayDownTime) onGatewayDownTime();
        else if (this == GatewayRssi) onGatewayRssi();
        else if (this == GatewaySnr) onGatewaySnr();
        else if (this == GatewayUplinkCount) onGatewayUplinkCount();
        else if (this == GatewayDownlinkCount) onGatewayDownlinkCount();
        else if (this == GatewayJoinRequestCount) onGatewayJoinRequestCount();
        else if (this == GatewayJoinAcceptCount) onGatewayJoinAcceptCount();
        else if (this == AwsAccountUplinkCount) onAwsAccountUplinkCount();
        else if (this == AwsAccountDownlinkCount) onAwsAccountDownlinkCount();
        else if (this == AwsAccountUplinkLostCount) onAwsAccountUplinkLostCount();
        else if (this == AwsAccountUplinkLostRate) onAwsAccountUplinkLostRate();
        else if (this == AwsAccountJoinRequestCount) onAwsAccountJoinRequestCount();
        else if (this == AwsAccountJoinAcceptCount) onAwsAccountJoinAcceptCount();
        else if (this == AwsAccountRoamingUplinkCount) onAwsAccountRoamingUplinkCount();
        else if (this == AwsAccountRoamingDownlinkCount) onAwsAccountRoamingDownlinkCount();
        else if (this == AwsAccountDeviceCount) onAwsAccountDeviceCount();
        else if (this == AwsAccountGatewayCount) onAwsAccountGatewayCount();
        else if (this == AwsAccountActiveDeviceCount) onAwsAccountActiveDeviceCount();
        else if (this == AwsAccountActiveGatewayCount) onAwsAccountActiveGatewayCount();
        else otherwise(Value);
    }
}
