namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the DeleteThingGroup operation.
/// </summary>
public sealed record DeleteThingGroupRequest
{
    /// <summary>
    /// The name of the thing group to delete.
    /// </summary>
    public required string ThingGroupName { get; init; }

    /// <summary>
    /// The expected version of the thing group to delete.
    /// </summary>
    public int? ExpectedVersion { get; init; }
}
