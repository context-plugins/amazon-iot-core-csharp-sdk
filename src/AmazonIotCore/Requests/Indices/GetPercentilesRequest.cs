using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the GetPercentiles operation.
/// </summary>
public sealed record GetPercentilesRequest
{
    public IndicesPercentilesRequest? Body { get; init; }
}
