using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.V2LoggingOptions;

/// <summary>
/// The inputs of the SetV2LoggingOptions2 operation.
/// </summary>
public sealed record SetV2LoggingOptions2Request
{
    public V2LoggingOptionsRequest? Body { get; init; }
}
