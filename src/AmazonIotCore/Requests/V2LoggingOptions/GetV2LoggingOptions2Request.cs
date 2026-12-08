namespace AmazonIotCore.Requests.V2LoggingOptions;

/// <summary>
/// The inputs of the GetV2LoggingOptions2 operation.
/// </summary>
public sealed record GetV2LoggingOptions2Request
{
    /// <summary>
    /// The flag is used to get all the event types and their respective configuration that event-based logging supports.
    /// </summary>
    public bool? Verbose { get; init; }
}
