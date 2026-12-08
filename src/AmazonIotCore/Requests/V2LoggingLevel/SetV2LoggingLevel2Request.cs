using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.V2LoggingLevel;

/// <summary>
/// The inputs of the SetV2LoggingLevel2 operation.
/// </summary>
public sealed record SetV2LoggingLevel2Request
{
    public V2LoggingLevelRequest? Body { get; init; }
}
