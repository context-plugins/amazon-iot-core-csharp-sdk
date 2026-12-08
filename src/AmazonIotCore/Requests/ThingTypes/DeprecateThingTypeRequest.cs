using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingTypes;

/// <summary>
/// The inputs of the DeprecateThingType operation.
/// </summary>
public sealed record DeprecateThingTypeRequest
{
    /// <summary>
    /// The name of the thing type to deprecate.
    /// </summary>
    public required string ThingTypeName { get; init; }

    public ThingTypesDeprecateRequest? Body { get; init; }
}
