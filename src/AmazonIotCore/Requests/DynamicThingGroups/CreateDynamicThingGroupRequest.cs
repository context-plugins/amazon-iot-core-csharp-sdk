using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.DynamicThingGroups;

/// <summary>
/// The inputs of the CreateDynamicThingGroup operation.
/// </summary>
public sealed record CreateDynamicThingGroupRequest
{
    /// <summary>
    /// The dynamic thing group name to create.
    /// </summary>
    public required string ThingGroupName { get; init; }

    public DynamicThingGroupsRequest? Body { get; init; }
}
