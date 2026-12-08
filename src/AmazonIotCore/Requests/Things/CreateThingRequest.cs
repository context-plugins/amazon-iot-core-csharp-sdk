using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the CreateThing operation.
/// </summary>
public sealed record CreateThingRequest
{
    /// <summary>
    /// The name of the thing to create. You can't change a thing's name after you create it. To change a thing's name, you must create a new thing, give it the new name, and then delete the old thing.
    /// </summary>
    public required string ThingName { get; init; }

    public ThingsRequest? Body { get; init; }
}
