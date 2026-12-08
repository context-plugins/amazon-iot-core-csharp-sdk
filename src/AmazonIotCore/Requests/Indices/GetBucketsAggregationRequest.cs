using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the GetBucketsAggregation operation.
/// </summary>
public sealed record GetBucketsAggregationRequest
{
    public IndicesBucketsRequest? Body { get; init; }
}
