namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the DescribeThingGroup operation.
/// </summary>
public sealed record DescribeThingGroupRequest
{
    /// <summary>
    /// The name of the thing group.
    /// </summary>
    public required string ThingGroupName { get; init; }
}
