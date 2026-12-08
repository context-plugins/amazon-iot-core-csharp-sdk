using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the UpdateMulticastGroup operation.
/// </summary>
public sealed record UpdateMulticastGroupRequest
{
    public required string Id { get; init; }

    public MulticastGroupsRequestUpdateMulticastGroup? Body { get; init; }
}
