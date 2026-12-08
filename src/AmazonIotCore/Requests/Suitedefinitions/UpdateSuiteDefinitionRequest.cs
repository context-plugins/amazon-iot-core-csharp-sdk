using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Suitedefinitions;

/// <summary>
/// The inputs of the UpdateSuiteDefinition operation.
/// </summary>
public sealed record UpdateSuiteDefinitionRequest
{
    /// <summary>
    /// Suite definition ID of the test suite to be updated.
    /// </summary>
    public required string SuiteDefinitionId { get; init; }

    public SuiteDefinitionsRequestUpdateSuiteDefinition? Body { get; init; }
}
