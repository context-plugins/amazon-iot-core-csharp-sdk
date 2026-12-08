using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingTypes;

/// <summary>
/// The inputs of the UpdateThingType operation.
/// </summary>
public sealed record UpdateThingTypeRequest
{
    /// <summary>
    /// The name of a thing type.
    /// </summary>
    public required string ThingTypeName { get; init; }

    public ThingTypesRequestUpdateThingType? Body { get; init; }
}
