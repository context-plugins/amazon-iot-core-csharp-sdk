using System;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.MetricValues;

/// <summary>
/// The inputs of the ListMetricValues operation.
/// </summary>
public sealed record ListMetricValuesRequest
{
    /// <summary>
    /// The name of the thing for which security profile metric values are returned.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The name of the security profile metric for which values are returned.
    /// </summary>
    public required string MetricName { get; init; }

    /// <summary>
    /// The start of the time period for which metric values are returned.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end of the time period for which metric values are returned.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The dimension name.
    /// </summary>
    public string? DimensionName { get; init; }

    /// <summary>
    /// The dimension value operator.
    /// </summary>
    public DimensionValueOperator? DimensionValueOperator { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
