using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Suiteruns;

/// <summary>
/// The inputs of the StartSuiteRun operation.
/// </summary>
public sealed record StartSuiteRunRequest
{
    /// <summary>
    /// Suite definition ID of the test suite.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }

    public SuiteDefinitionsSuiteRunsRequest? Body { get; init; }
}
