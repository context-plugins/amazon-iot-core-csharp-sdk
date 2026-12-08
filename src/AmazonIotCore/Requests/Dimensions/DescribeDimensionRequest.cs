namespace AmazonIotCore.Requests.Dimensions;

/// <summary>
/// The inputs of the DescribeDimension operation.
/// </summary>
public sealed record DescribeDimensionRequest
{
    /// <summary>
    /// The unique identifier for the dimension.
    /// </summary>
    public required string Name { get; init; }
}
