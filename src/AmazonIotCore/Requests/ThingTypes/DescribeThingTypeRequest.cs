namespace AmazonIotCore.Requests.ThingTypes;

/// <summary>
/// The inputs of the DescribeThingType operation.
/// </summary>
public sealed record DescribeThingTypeRequest
{
    /// <summary>
    /// The name of the thing type.
    /// </summary>
    public required string ThingTypeName { get; init; }
}
