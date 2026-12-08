using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.V2LoggingLevel;

/// <summary>
/// The inputs of the DeleteV2LoggingLevel2 operation.
/// </summary>
public sealed record DeleteV2LoggingLevel2Request
{
    /// <summary>
    /// The type of resource for which you are configuring logging. Must be DEFAULT, THING_GROUP, CLIENT_ID, SOURCE_IP, or PRINCIPAL_ID.
    /// </summary>
    public required TargetTypeVariantQipmwb TargetType { get; init; }

    /// <summary>
    /// The name of the resource for which you are configuring logging.
    /// </summary>
    public required string TargetName { get; init; }
}
