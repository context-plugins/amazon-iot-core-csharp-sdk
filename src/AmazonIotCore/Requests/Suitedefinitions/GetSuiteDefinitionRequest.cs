namespace AmazonIotCore.Requests.Suitedefinitions;

/// <summary>
/// The inputs of the GetSuiteDefinition operation.
/// </summary>
public sealed record GetSuiteDefinitionRequest
{
    /// <summary>
    /// Suite definition ID of the test suite to get.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite definition version of the test suite to get.
    /// </summary>
    public string? SuiteDefinitionVersion { get; init; }
}
