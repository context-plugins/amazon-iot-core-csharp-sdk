namespace AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

/// <summary>
/// The inputs of the ListWirelessDeviceImportTasks2 operation.
/// </summary>
public sealed record ListWirelessDeviceImportTasks2Request
{
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
