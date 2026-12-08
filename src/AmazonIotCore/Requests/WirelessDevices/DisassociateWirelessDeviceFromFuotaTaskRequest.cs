namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the DisassociateWirelessDeviceFromFuotaTask operation.
/// </summary>
public sealed record DisassociateWirelessDeviceFromFuotaTaskRequest
{
    public required string Id { get; init; }

    public required string WirelessDeviceId { get; init; }
}
