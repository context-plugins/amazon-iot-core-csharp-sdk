using AmazonIotCore.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePosition operation.
/// </summary>
public sealed record UpdatePositionRequest
{
    /// <summary>
    /// Resource identifier of the resource for which position is updated.
    /// </summary>
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// Resource type of the resource for which position is updated.
    /// </summary>
    public required ResourceTypeAwsIoTOperationsApi ResourceType { get; init; }

    public PositionsRequest? Body { get; init; }
}
