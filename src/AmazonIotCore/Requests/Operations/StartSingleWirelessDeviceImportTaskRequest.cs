using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the StartSingleWirelessDeviceImportTask operation.
/// </summary>
public sealed record StartSingleWirelessDeviceImportTaskRequest
{
    public WirelessSingleDeviceImportTaskRequest? Body { get; init; }
}
