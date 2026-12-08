using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the RemoveThingFromThingGroup operation.
/// </summary>
public sealed record RemoveThingFromThingGroupRequest
{
    public ThingGroupsRemoveThingFromThingGroupRequest? Body { get; init; }
}
