using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the UpdateThingGroupsForThing operation.
/// </summary>
public sealed record UpdateThingGroupsForThingRequest
{
    public ThingGroupsUpdateThingGroupsForThingRequest? Body { get; init; }
}
