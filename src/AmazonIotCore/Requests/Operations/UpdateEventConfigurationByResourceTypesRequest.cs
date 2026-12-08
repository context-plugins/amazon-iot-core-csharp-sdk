using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the UpdateEventConfigurationByResourceTypes operation.
/// </summary>
public sealed record UpdateEventConfigurationByResourceTypesRequest
{
    public GetEventConfigurationByResourceTypesResponse? Body { get; init; }
}
