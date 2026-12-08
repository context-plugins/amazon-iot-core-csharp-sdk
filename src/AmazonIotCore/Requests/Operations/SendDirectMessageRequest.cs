using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the SendDirectMessage operation.
/// </summary>
public sealed record SendDirectMessageRequest
{
    /// <summary>
    /// The unique identifier of the MQTT client to send the message to. Client IDs must not exceed 128 characters and can't start with a dollar sign ($). MQTT client IDs must be URL encoded (percent-encoded) when they contain characters that are not valid in HTTP requests, such as spaces, forward slashes (/), and UTF-8 characters. For more information, see Amazon Web Services IoT Core message broker and protocol limits and quotas.
    /// </summary>
    public required string ClientId { get; init; }

    /// <summary>
    /// The topic of the outbound MQTT Publish message to the receiving client. For more information, see Amazon Web Services IoT Core message broker and protocol limits and quotas.
    /// </summary>
    public required string Topic { get; init; }

    /// <summary>
    /// The MQTT5 content type property forwarded to the receiving client (for example, application/json).
    /// </summary>
    public string? ContentTypeQuery { get; init; }

    /// <summary>
    /// A UTF-8 encoded string that's used as the topic name for a response message. The response topic describes the topic which the receiver should publish to as part of the request-response flow. The topic must not contain wildcard characters. For more information, see Amazon Web Services IoT Core message broker and protocol limits and quotas.
    /// </summary>
    public string? ResponseTopic { get; init; }

    /// <summary>
    /// A Boolean value that specifies whether to wait for delivery confirmation from the receiving client. When set to true, the API delivers the message at QoS 1 and waits for the client to send a delivery confirmation (PUBACK) before returning a successful response. If delivery confirmation is not received within the specified timeout period, the API returns HTTP 504. When set to false, the API delivers the message at QoS 0 and returns after Amazon Web Services IoT Core attempts to deliver the message. Valid values: true | false Default value: false
    /// </summary>
    public bool? Confirmation { get; init; }

    /// <summary>
    /// An integer that represents the maximum time, in seconds, to wait for a delivery confirmation (PUBACK) from the receiving client after the message has been delivered. This parameter is only used when confirmation is set to true. If confirmation is false, this parameter is ignored. The total API response time may be higher than this value due to internal processing. Set your HTTP client timeout to a value greater than this parameter. Valid range: 1 to 15 seconds. Default value: 5 seconds.
    /// </summary>
    public int? Timeout { get; init; }

    /// <summary>
    /// A JSON string that contains an array of JSON objects. If you don't use Amazon Web Services SDK or CLI, you must encode the JSON string to base64 format before adding it to the HTTP header. userProperties is an HTTP header value in the API. For MQTT 3.1.1 clients, user properties are silently dropped. The following example userProperties parameter is a JSON string which represents two User Properties. Note that it needs to be base64-encoded: [{"deviceName": "alpha"}, {"deviceCnt": "45"}]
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
