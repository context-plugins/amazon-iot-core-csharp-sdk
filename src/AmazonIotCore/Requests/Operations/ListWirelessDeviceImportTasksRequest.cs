namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the ListWirelessDeviceImportTasks operation.
/// </summary>
public sealed record ListWirelessDeviceImportTasksRequest
{
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
