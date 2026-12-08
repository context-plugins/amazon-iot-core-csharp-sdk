using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the custom metric. The type number only takes a single metric value as an input, but when you submit the metrics value in the DeviceMetrics report, you must pass it as an array with a single value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricTypeCustomMetricRequest>))]
public sealed class MetricTypeCustomMetricRequest : OpenStringEnum<MetricTypeCustomMetricRequest>
{
    private MetricTypeCustomMetricRequest(string value) : base(value)
    {
    }

    public static readonly MetricTypeCustomMetricRequest StringList = new("string-list");

    public static readonly MetricTypeCustomMetricRequest IpAddressList = new("ip-address-list");

    public static readonly MetricTypeCustomMetricRequest NumberList = new("number-list");

    public static readonly MetricTypeCustomMetricRequest Number = new("number");

    public TResult Match<TResult>(Func<TResult> onStringList,
        Func<TResult> onIpAddressList,
        Func<TResult> onNumberList,
        Func<TResult> onNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StringList => onStringList(),
            _ when this == IpAddressList => onIpAddressList(),
            _ when this == NumberList => onNumberList(),
            _ when this == Number => onNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onStringList,
        Action onIpAddressList,
        Action onNumberList,
        Action onNumber,
        Action<string> otherwise)
    {
        if (this == StringList) onStringList();
        else if (this == IpAddressList) onIpAddressList();
        else if (this == NumberList) onNumberList();
        else if (this == Number) onNumber();
        else otherwise(Value);
    }
}
