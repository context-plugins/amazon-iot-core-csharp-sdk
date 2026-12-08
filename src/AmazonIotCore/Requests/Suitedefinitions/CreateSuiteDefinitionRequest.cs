using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Suitedefinitions;

/// <summary>
/// The inputs of the CreateSuiteDefinition operation.
/// </summary>
public sealed record CreateSuiteDefinitionRequest
{
    public SuiteDefinitionsRequest? Body { get; init; }
}
