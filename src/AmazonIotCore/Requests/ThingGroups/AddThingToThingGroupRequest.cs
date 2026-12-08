using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the AddThingToThingGroup operation.
/// </summary>
public sealed record AddThingToThingGroupRequest
{
    public ThingGroupsAddThingToThingGroupRequest? Body { get; init; }
}
