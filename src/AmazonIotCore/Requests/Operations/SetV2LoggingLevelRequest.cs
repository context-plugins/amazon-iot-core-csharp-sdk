using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the SetV2LoggingLevel operation.
/// </summary>
public sealed record SetV2LoggingLevelRequest
{
    public V2LoggingLevelRequest? Body { get; init; }
}
