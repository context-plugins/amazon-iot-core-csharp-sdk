using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

/// <summary>
/// The inputs of the StartWirelessDeviceImportTask operation.
/// </summary>
public sealed record StartWirelessDeviceImportTaskRequest
{
    public WirelessDeviceImportTaskRequestStartWirelessDeviceImportTask? Body { get; init; }
}
