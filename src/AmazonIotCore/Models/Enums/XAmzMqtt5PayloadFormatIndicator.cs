using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzMqtt5PayloadFormatIndicator>))]
public sealed class XAmzMqtt5PayloadFormatIndicator : OpenStringEnum<XAmzMqtt5PayloadFormatIndicator>
{
    private XAmzMqtt5PayloadFormatIndicator(string value) : base(value)
    {
    }

    public static readonly XAmzMqtt5PayloadFormatIndicator UnspecifiedBytes = new("UNSPECIFIED_BYTES");

    public static readonly XAmzMqtt5PayloadFormatIndicator Utf8Data = new("UTF8_DATA");

    public TResult Match<TResult>(Func<TResult> onUnspecifiedBytes,
        Func<TResult> onUtf8Data,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnspecifiedBytes => onUnspecifiedBytes(),
            _ when this == Utf8Data => onUtf8Data(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnspecifiedBytes, Action onUtf8Data, Action<string> otherwise)
    {
        if (this == UnspecifiedBytes) onUnspecifiedBytes();
        else if (this == Utf8Data) onUtf8Data();
        else otherwise(Value);
    }
}
