using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.LoggingOptionsApi;

/// <summary>
/// The inputs of the SetLoggingOptions operation.
/// </summary>
public sealed record SetLoggingOptionsRequest
{
    public LoggingOptionsPayload? Body { get; init; }
}
