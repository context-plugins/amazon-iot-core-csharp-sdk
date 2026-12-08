using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the UpdateThingGroup operation.
/// </summary>
public sealed record UpdateThingGroupRequest
{
    /// <summary>
    /// The thing group to update.
    /// </summary>
    public required string ThingGroupName { get; init; }

    public ThingGroupsRequestUpdateThingGroup? Body { get; init; }
}
