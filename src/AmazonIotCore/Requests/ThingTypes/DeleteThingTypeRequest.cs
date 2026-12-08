namespace AmazonIotCore.Requests.ThingTypes;

/// <summary>
/// The inputs of the DeleteThingType operation.
/// </summary>
public sealed record DeleteThingTypeRequest
{
    /// <summary>
    /// The name of the thing type.
    /// </summary>
    public required string ThingTypeName { get; init; }
}
