using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// An enumerated string that speciﬁes the application-layer protocol. SECURE_MQTT - MQTT over TLS. MQTT_WSS - MQTT over WebSocket. HTTPS - HTTP over TLS. DEFAULT - Use a combination of port and Application Layer Protocol Negotiation (ALPN) to specify application_layer protocol. For more information, see Device communication protocols.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationProtocol>))]
public sealed class ApplicationProtocol : OpenStringEnum<ApplicationProtocol>
{
    private ApplicationProtocol(string value) : base(value)
    {
    }

    public static readonly ApplicationProtocol SecureMqtt = new("SECURE_MQTT");

    public static readonly ApplicationProtocol MqttWss = new("MQTT_WSS");

    public static readonly ApplicationProtocol Https = new("HTTPS");

    public static readonly ApplicationProtocol Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onSecureMqtt,
        Func<TResult> onMqttWss,
        Func<TResult> onHttps,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SecureMqtt => onSecureMqtt(),
            _ when this == MqttWss => onMqttWss(),
            _ when this == Https => onHttps(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecureMqtt, Action onMqttWss, Action onHttps, Action onDefault, Action<string> otherwise)
    {
        if (this == SecureMqtt) onSecureMqtt();
        else if (this == MqttWss) onMqttWss();
        else if (this == Https) onHttps();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
