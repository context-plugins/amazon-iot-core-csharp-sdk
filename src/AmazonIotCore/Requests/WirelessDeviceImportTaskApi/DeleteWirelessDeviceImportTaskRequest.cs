namespace AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

/// <summary>
/// The inputs of the DeleteWirelessDeviceImportTask operation.
/// </summary>
public sealed record DeleteWirelessDeviceImportTaskRequest
{
    /// <summary>
    /// The unique identifier of the import task to be deleted.
    /// </summary>
    public required string Id { get; init; }
}
