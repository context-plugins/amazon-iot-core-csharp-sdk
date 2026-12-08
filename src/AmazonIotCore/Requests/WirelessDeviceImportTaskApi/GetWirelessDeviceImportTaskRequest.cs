namespace AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

/// <summary>
/// The inputs of the GetWirelessDeviceImportTask operation.
/// </summary>
public sealed record GetWirelessDeviceImportTaskRequest
{
    /// <summary>
    /// The identifier of the import task for which information is requested.
    /// </summary>
    public required string Id { get; init; }
}
