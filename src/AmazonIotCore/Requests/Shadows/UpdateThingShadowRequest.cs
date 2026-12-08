namespace AmazonIotCore.Requests.Shadows;

/// <summary>
/// The inputs of the UpdateThingShadow operation.
/// </summary>
public sealed record UpdateThingShadowRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The name of the shadow.
    /// </summary>
    public string? Name { get; init; }

    public string? Body { get; init; }
}
