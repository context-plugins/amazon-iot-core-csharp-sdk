namespace AmazonIotCore.Requests.LogLevels;

/// <summary>
/// The inputs of the GetResourceLogLevel operation.
/// </summary>
public sealed record GetResourceLogLevelRequest
{
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// The type of resource, which can be WirelessDevice, WirelessGateway, or FuotaTask.
    /// </summary>
    public required string ResourceType { get; init; }
}
