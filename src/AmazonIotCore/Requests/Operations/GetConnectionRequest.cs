namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetConnection operation.
/// </summary>
public sealed record GetConnectionRequest
{
    /// <summary>
    /// The unique identifier of the MQTT client to retrieve connection information. The client ID can't start with a dollar sign ($). MQTT client IDs must be URL encoded (percent-encoded) when they contain characters that are not valid in HTTP requests, such as spaces, forward slashes (/), and UTF-8 characters.
    /// </summary>
    public required string ClientId { get; init; }

    /// <summary>
    /// Specifies if socket information (sourcePort, targetPort, sourceIp, targetIp) should be included in the GetConnection response. Set to TRUE to include socket information. Set to FALSE to omit socket information. By default, this is set to FALSE. See the developer guide for how to authorize this parameter.
    /// </summary>
    public bool? IncludeSocketInformation { get; init; }
}
