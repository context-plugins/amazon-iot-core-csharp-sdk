using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.LogLevels;

/// <summary>
/// The inputs of the UpdateLogLevelsByResourceTypes operation.
/// </summary>
public sealed record UpdateLogLevelsByResourceTypesRequest
{
    public GetLogLevelsByResourceTypesResponse? Body { get; init; }
}
