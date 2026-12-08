using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Data;

/// <summary>
/// The inputs of the SendDataToMulticastGroup operation.
/// </summary>
public sealed record SendDataToMulticastGroupRequest
{
    public required string Id { get; init; }

    public MulticastGroupsDataRequest? Body { get; init; }
}
