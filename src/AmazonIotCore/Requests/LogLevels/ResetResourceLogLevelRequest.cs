namespace AmazonIotCore.Requests.LogLevels;

/// <summary>
/// The inputs of the ResetResourceLogLevel operation.
/// </summary>
public sealed record ResetResourceLogLevelRequest
{
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// The type of resource, which can be WirelessDevice, WirelessGateway, or FuotaTask.
    /// </summary>
    public required string ResourceType { get; init; }
}
