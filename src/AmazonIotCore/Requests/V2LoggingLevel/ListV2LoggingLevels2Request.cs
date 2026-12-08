using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.V2LoggingLevel;

/// <summary>
/// The inputs of the ListV2LoggingLevels2 operation.
/// </summary>
public sealed record ListV2LoggingLevels2Request
{
    /// <summary>
    /// The type of resource for which you are configuring logging. Must be DEFAULT, THING_GROUP, CLIENT_ID, SOURCE_IP, or PRINCIPAL_ID.
    /// </summary>
    public TargetTypeVariantQipmwb? TargetType { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
