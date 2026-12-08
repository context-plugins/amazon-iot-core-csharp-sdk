using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Dimensions;

/// <summary>
/// The inputs of the CreateDimension operation.
/// </summary>
public sealed record CreateDimensionRequest
{
    /// <summary>
    /// A unique identifier for the dimension. Choose something that describes the type and value to make it easy to remember what it does.
    /// </summary>
    public required string Name { get; init; }

    public DimensionsRequest? Body { get; init; }
}
