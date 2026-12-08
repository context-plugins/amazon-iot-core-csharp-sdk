using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the CreateThingGroup operation.
/// </summary>
public sealed record CreateThingGroupRequest
{
    /// <summary>
    /// The thing group name to create.
    /// </summary>
    public required string ThingGroupName { get; init; }

    public ThingGroupsRequest? Body { get; init; }
}
