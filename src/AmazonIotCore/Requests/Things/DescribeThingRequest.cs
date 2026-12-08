namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the DescribeThing operation.
/// </summary>
public sealed record DescribeThingRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }
}
