namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetSuiteRunReport operation.
/// </summary>
public sealed record GetSuiteRunReportRequest
{
    /// <summary>
    /// Suite definition ID of the test suite.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite run ID of the test suite run.
    /// </summary>
    public required string SuiteRunId { get; init; }
}
