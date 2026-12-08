namespace AmazonIotCore.Requests.DynamicThingGroups;

/// <summary>
/// The inputs of the DeleteDynamicThingGroup operation.
/// </summary>
public sealed record DeleteDynamicThingGroupRequest
{
    /// <summary>
    /// The name of the dynamic thing group to delete.
    /// </summary>
    public required string ThingGroupName { get; init; }

    /// <summary>
    /// The expected version of the dynamic thing group to delete.
    /// </summary>
    public int? ExpectedVersion { get; init; }
}
