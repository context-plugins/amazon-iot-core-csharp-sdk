using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetPosition operation.
/// </summary>
public sealed record GetPositionRequest
{
    /// <summary>
    /// Resource identifier used to retrieve the position information.
    /// </summary>
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// Resource type of the resource for which position information is retrieved.
    /// </summary>
    public required ResourceTypeAwsIoTOperationsApi ResourceType { get; init; }
}
