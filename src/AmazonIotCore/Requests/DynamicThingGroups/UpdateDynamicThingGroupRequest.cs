using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.DynamicThingGroups;

/// <summary>
/// The inputs of the UpdateDynamicThingGroup operation.
/// </summary>
public sealed record UpdateDynamicThingGroupRequest
{
    /// <summary>
    /// The name of the dynamic thing group to update.
    /// </summary>
    public required string ThingGroupName { get; init; }

    public DynamicThingGroupsRequestUpdateDynamicThingGroup? Body { get; init; }
}
