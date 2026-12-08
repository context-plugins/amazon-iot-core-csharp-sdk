namespace AmazonIotCore.Requests.Suitedefinitions;

/// <summary>
/// The inputs of the DeleteSuiteDefinition operation.
/// </summary>
public sealed record DeleteSuiteDefinitionRequest
{
    /// <summary>
    /// Suite definition ID of the test suite to be deleted.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }
}
