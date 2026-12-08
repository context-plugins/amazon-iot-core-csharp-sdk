using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Indexing;

/// <summary>
/// The inputs of the UpdateIndexingConfiguration operation.
/// </summary>
public sealed record UpdateIndexingConfigurationRequest
{
    public GetIndexingConfigurationResponse? Body { get; init; }
}
