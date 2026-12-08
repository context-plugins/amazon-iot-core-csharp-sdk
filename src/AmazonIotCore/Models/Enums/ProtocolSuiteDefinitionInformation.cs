using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Gets the MQTT protocol that is configured in the suite definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolSuiteDefinitionInformation>))]
public sealed class ProtocolSuiteDefinitionInformation : OpenStringEnum<ProtocolSuiteDefinitionInformation>
{
    private ProtocolSuiteDefinitionInformation(string value) : base(value)
    {
    }

    public static readonly ProtocolSuiteDefinitionInformation MqttV311 = new("MqttV3_1_1");

    public static readonly ProtocolSuiteDefinitionInformation MqttV5 = new("MqttV5");

    public static readonly ProtocolSuiteDefinitionInformation MqttV311OverWebSocket = new("MqttV3_1_1_OverWebSocket");

    public static readonly ProtocolSuiteDefinitionInformation MqttV5OverWebSocket = new("MqttV5_OverWebSocket");

    public TResult Match<TResult>(Func<TResult> onMqttV311,
        Func<TResult> onMqttV5,
        Func<TResult> onMqttV311OverWebSocket,
        Func<TResult> onMqttV5OverWebSocket,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MqttV311 => onMqttV311(),
            _ when this == MqttV5 => onMqttV5(),
            _ when this == MqttV311OverWebSocket => onMqttV311OverWebSocket(),
            _ when this == MqttV5OverWebSocket => onMqttV5OverWebSocket(),
            _ => otherwise(Value)
        };

    public void Match(Action onMqttV311,
        Action onMqttV5,
        Action onMqttV311OverWebSocket,
        Action onMqttV5OverWebSocket,
        Action<string> otherwise)
    {
        if (this == MqttV311) onMqttV311();
        else if (this == MqttV5) onMqttV5();
        else if (this == MqttV311OverWebSocket) onMqttV311OverWebSocket();
        else if (this == MqttV5OverWebSocket) onMqttV5OverWebSocket();
        else otherwise(Value);
    }
}
