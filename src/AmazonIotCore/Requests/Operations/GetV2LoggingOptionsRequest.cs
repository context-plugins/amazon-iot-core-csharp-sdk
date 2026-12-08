namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetV2LoggingOptions operation.
/// </summary>
public sealed record GetV2LoggingOptionsRequest
{
    /// <summary>
    /// The flag is used to get all the event types and their respective configuration that event-based logging supports.
    /// </summary>
    public bool? Verbose { get; init; }
}
