using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetPositionEstimate operation.
/// </summary>
public sealed record GetPositionEstimateRequest
{
    public PositionEstimateRequest? Body { get; init; }
}
