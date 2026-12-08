namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the DeleteThing operation.
/// </summary>
public sealed record DeleteThingRequest
{
    /// <summary>
    /// The name of the thing to delete.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The expected version of the thing record in the registry. If the version of the record in the registry does not match the expected version specified in the request, the DeleteThing request is rejected with a VersionConflictException.
    /// </summary>
    public int? ExpectedVersion { get; init; }
}
