using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the RegisterThing operation.
/// </summary>
public sealed record RegisterThingRequest
{
    public ThingsRequestRegisterThing? Body { get; init; }
}
