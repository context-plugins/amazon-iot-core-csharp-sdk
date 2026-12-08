using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

/// <summary>
/// The inputs of the UpdateWirelessDeviceImportTask operation.
/// </summary>
public sealed record UpdateWirelessDeviceImportTaskRequest
{
    /// <summary>
    /// The identifier of the import task to be updated.
    /// </summary>
    public required string Id { get; init; }

    public WirelessDeviceImportTaskRequest? Body { get; init; }
}
