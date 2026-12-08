using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the GetStatistics operation.
/// </summary>
public sealed record GetStatisticsRequest
{
    public IndicesStatisticsRequest? Body { get; init; }
}
