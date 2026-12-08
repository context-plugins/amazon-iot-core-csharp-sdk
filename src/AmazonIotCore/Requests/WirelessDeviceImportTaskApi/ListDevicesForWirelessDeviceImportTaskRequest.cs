using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

/// <summary>
/// The inputs of the ListDevicesForWirelessDeviceImportTask operation.
/// </summary>
public sealed record ListDevicesForWirelessDeviceImportTaskRequest
{
    /// <summary>
    /// The identifier of the import task for which wireless devices are listed.
    /// </summary>
    public required string Id { get; init; }

    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The status of the devices in the import task.
    /// </summary>
    public StatusListDevicesForWirelessDeviceImportTask? Status { get; init; }
}
