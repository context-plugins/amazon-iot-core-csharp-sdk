using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the UpdateThing operation.
/// </summary>
public sealed record UpdateThingRequest
{
    /// <summary>
    /// The name of the thing to update. You can't change a thing's name. To change a thing's name, you must create a new thing, give it the new name, and then delete the old thing.
    /// </summary>
    public required string ThingName { get; init; }

    public ThingsRequestUpdateThing? Body { get; init; }
}
