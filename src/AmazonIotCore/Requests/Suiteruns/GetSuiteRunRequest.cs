namespace AmazonIotCore.Requests.Suiteruns;

/// <summary>
/// The inputs of the GetSuiteRun operation.
/// </summary>
public sealed record GetSuiteRunRequest
{
    /// <summary>
    /// Suite definition ID for the test suite run.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite run ID for the test suite run.
    /// </summary>
    public required string SuiteRunId { get; init; }
}
