using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.LogLevels;

/// <summary>
/// The inputs of the PutResourceLogLevel operation.
/// </summary>
public sealed record PutResourceLogLevelRequest
{
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// The type of resource, which can be WirelessDevice, WirelessGateway, or FuotaTask.
    /// </summary>
    public required string ResourceType { get; init; }

    public LogLevelsRequestPutResourceLogLevel? Body { get; init; }
}
