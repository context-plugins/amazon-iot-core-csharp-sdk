using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the Publish operation.
/// </summary>
public sealed record PublishRequest
{
    /// <summary>
    /// The name of the MQTT topic.
    /// </summary>
    public required string Topic { get; init; }

    /// <summary>
    /// The Quality of Service (QoS) level. The default QoS level is 0.
    /// </summary>
    public int? Qos { get; init; }

    /// <summary>
    /// A Boolean value that determines whether to set the RETAIN flag when the message is published. Setting the RETAIN flag causes the message to be retained and sent to new subscribers to the topic. Valid values: true | false Default value: false
    /// </summary>
    public bool? Retain { get; init; }

    /// <summary>
    /// A UTF-8 encoded string that describes the content of the publishing message.
    /// </summary>
    public string? ContentTypeQuery { get; init; }

    /// <summary>
    /// A UTF-8 encoded string that's used as the topic name for a response message. The response topic is used to describe the topic which the receiver should publish to as part of the request-response flow. The topic must not contain wildcard characters.
    /// </summary>
    public string? ResponseTopic { get; init; }

    /// <summary>
    /// A user-defined integer value that represents the message expiry interval in seconds. If absent, the message doesn't expire. For more information about the limits of messageExpiry, see Amazon Web Services IoT Core message broker and protocol limits and quotas from the Amazon Web Services Reference Guide.
    /// </summary>
    public int? MessageExpiry { get; init; }

    /// <summary>
    /// A JSON string that contains an array of JSON objects. If you don’t use Amazon Web Services SDK or CLI, you must encode the JSON string to base64 format before adding it to the HTTP header. userProperties is an HTTP header value in the API. The following example userProperties parameter is a JSON string which represents two User Properties. Note that it needs to be base64-encoded: [{"deviceName": "alpha"}, {"deviceCnt": "45"}]
    /// </summary>
    public string? XAmzMqtt5UserProperties { get; init; }

    /// <summary>
    /// An Enum string value that indicates whether the payload is formatted as UTF-8. payloadFormatIndicator is an HTTP header value in the API.
    /// </summary>
    public XAmzMqtt5PayloadFormatIndicator? XAmzMqtt5PayloadFormatIndicator { get; init; }

    /// <summary>
    /// The base64-encoded binary data used by the sender of the request message to identify which request the response message is for when it's received. correlationData is an HTTP header value in the API.
    /// </summary>
    public string? XAmzMqtt5CorrelationData { get; init; }

    public string? Body { get; init; }
}
