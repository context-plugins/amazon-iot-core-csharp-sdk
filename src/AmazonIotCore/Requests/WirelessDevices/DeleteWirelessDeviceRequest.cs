namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the DeleteWirelessDevice operation.
/// </summary>
public sealed record DeleteWirelessDeviceRequest
{
    /// <summary>
    /// The ID of the resource to delete.
    /// </summary>
    public required string Id { get; init; }
}
