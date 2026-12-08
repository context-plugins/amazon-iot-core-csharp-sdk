namespace AmazonIotCore.Requests.Shadows;

/// <summary>
/// The inputs of the DeleteThingShadow operation.
/// </summary>
public sealed record DeleteThingShadowRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The name of the shadow.
    /// </summary>
    public string? Name { get; init; }
}
