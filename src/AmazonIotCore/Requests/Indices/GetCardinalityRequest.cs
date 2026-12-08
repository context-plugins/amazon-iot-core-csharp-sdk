using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the GetCardinality operation.
/// </summary>
public sealed record GetCardinalityRequest
{
    public IndicesCardinalityRequest? Body { get; init; }
}
