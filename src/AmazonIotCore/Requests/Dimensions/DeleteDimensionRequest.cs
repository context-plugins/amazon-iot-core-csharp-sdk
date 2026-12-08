namespace AmazonIotCore.Requests.Dimensions;

/// <summary>
/// The inputs of the DeleteDimension operation.
/// </summary>
public sealed record DeleteDimensionRequest
{
    /// <summary>
    /// The unique identifier for the dimension that you want to delete.
    /// </summary>
    public required string Name { get; init; }
}
