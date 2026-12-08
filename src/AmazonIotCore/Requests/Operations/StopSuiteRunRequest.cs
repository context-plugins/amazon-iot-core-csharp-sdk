namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the StopSuiteRun operation.
/// </summary>
public sealed record StopSuiteRunRequest
{
    /// <summary>
    /// Suite definition ID of the test suite run to be stopped.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite run ID of the test suite run to be stopped.
    /// </summary>
    public required string SuiteRunId { get; init; }
}
