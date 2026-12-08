using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the SetV2LoggingOptions operation.
/// </summary>
public sealed record SetV2LoggingOptionsRequest
{
    public V2LoggingOptionsRequest? Body { get; init; }
}
