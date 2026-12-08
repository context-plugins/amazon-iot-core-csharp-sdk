using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The name of the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricNameSummaryMetricQuery>))]
public sealed class MetricNameSummaryMetricQuery : OpenStringEnum<MetricNameSummaryMetricQuery>
{
    private MetricNameSummaryMetricQuery(string value) : base(value)
    {
    }

    public static readonly MetricNameSummaryMetricQuery DeviceRssi = new("DeviceRSSI");

    public static readonly MetricNameSummaryMetricQuery DeviceSnr = new("DeviceSNR");

    public static readonly MetricNameSummaryMetricQuery DeviceRoamingRssi = new("DeviceRoamingRSSI");

    public static readonly MetricNameSummaryMetricQuery DeviceRoamingSnr = new("DeviceRoamingSNR");

    public static readonly MetricNameSummaryMetricQuery DeviceUplinkCount = new("DeviceUplinkCount");

    public static readonly MetricNameSummaryMetricQuery DeviceDownlinkCount = new("DeviceDownlinkCount");

    public static readonly MetricNameSummaryMetricQuery DeviceUplinkLostCount = new("DeviceUplinkLostCount");

    public static readonly MetricNameSummaryMetricQuery DeviceUplinkLostRate = new("DeviceUplinkLostRate");

    public static readonly MetricNameSummaryMetricQuery DeviceJoinRequestCount = new("DeviceJoinRequestCount");

    public static readonly MetricNameSummaryMetricQuery DeviceJoinAcceptCount = new("DeviceJoinAcceptCount");

    public static readonly MetricNameSummaryMetricQuery DeviceRoamingUplinkCount = new("DeviceRoamingUplinkCount");

    public static readonly MetricNameSummaryMetricQuery DeviceRoamingDownlinkCount = new("DeviceRoamingDownlinkCount");

    public static readonly MetricNameSummaryMetricQuery GatewayUpTime = new("GatewayUpTime");

    public static readonly MetricNameSummaryMetricQuery GatewayDownTime = new("GatewayDownTime");

    public static readonly MetricNameSummaryMetricQuery GatewayRssi = new("GatewayRSSI");

    public static readonly MetricNameSummaryMetricQuery GatewaySnr = new("GatewaySNR");

    public static readonly MetricNameSummaryMetricQuery GatewayUplinkCount = new("GatewayUplinkCount");

    public static readonly MetricNameSummaryMetricQuery GatewayDownlinkCount = new("GatewayDownlinkCount");

    public static readonly MetricNameSummaryMetricQuery GatewayJoinRequestCount = new("GatewayJoinRequestCount");

    public static readonly MetricNameSummaryMetricQuery GatewayJoinAcceptCount = new("GatewayJoinAcceptCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountUplinkCount = new("AwsAccountUplinkCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountDownlinkCount = new("AwsAccountDownlinkCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountUplinkLostCount = new("AwsAccountUplinkLostCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountUplinkLostRate = new("AwsAccountUplinkLostRate");

    public static readonly MetricNameSummaryMetricQuery AwsAccountJoinRequestCount = new("AwsAccountJoinRequestCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountJoinAcceptCount = new("AwsAccountJoinAcceptCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountRoamingUplinkCount = new(
        "AwsAccountRoamingUplinkCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountRoamingDownlinkCount = new(
        "AwsAccountRoamingDownlinkCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountDeviceCount = new("AwsAccountDeviceCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountGatewayCount = new("AwsAccountGatewayCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountActiveDeviceCount = new(
        "AwsAccountActiveDeviceCount");

    public static readonly MetricNameSummaryMetricQuery AwsAccountActiveGatewayCount = new(
        "AwsAccountActiveGatewayCount");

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
