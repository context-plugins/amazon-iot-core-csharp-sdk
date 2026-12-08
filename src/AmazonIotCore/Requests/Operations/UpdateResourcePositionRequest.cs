using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the UpdateResourcePosition operation.
/// </summary>
public sealed record UpdateResourcePositionRequest
{
    /// <summary>
    /// The identifier of the resource for which position information is updated. It can be the wireless device ID or the wireless gateway ID, depending on the resource type.
    /// </summary>
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// The type of resource for which position information is updated, which can be a wireless device or a wireless gateway.
    /// </summary>
    public required ResourceTypeAwsIoTOperationsApi ResourceType { get; init; }

    public string? Body { get; init; }
}
