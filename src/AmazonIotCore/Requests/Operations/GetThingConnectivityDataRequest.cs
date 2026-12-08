using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetThingConnectivityData operation.
/// </summary>
public sealed record GetThingConnectivityDataRequest
{
    /// <summary>
    /// The name of your IoT thing.
    /// </summary>
    public required string ThingName { get; init; }

    public ThingsConnectivityDataRequest? Body { get; init; }
}
