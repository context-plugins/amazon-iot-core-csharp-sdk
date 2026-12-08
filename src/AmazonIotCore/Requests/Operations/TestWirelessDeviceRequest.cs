namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the TestWirelessDevice operation.
/// </summary>
public sealed record TestWirelessDeviceRequest
{
    /// <summary>
    /// The ID of the wireless device to test.
    /// </summary>
    public required string Id { get; init; }
}
