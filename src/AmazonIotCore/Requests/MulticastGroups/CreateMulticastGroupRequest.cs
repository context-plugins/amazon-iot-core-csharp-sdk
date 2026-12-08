using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the CreateMulticastGroup operation.
/// </summary>
public sealed record CreateMulticastGroupRequest
{
    public MulticastGroupsRequest? Body { get; init; }
}
