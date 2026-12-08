using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingTypes;

/// <summary>
/// The inputs of the CreateThingType operation.
/// </summary>
public sealed record CreateThingTypeRequest
{
    /// <summary>
    /// The name of the thing type.
    /// </summary>
    public required string ThingTypeName { get; init; }

    public ThingTypesRequest? Body { get; init; }
}
