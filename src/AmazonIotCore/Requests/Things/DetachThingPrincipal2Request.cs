namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the DetachThingPrincipal2 operation.
/// </summary>
public sealed record DetachThingPrincipal2Request
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// If the principal is a certificate, this value must be ARN of the certificate. If the principal is an Amazon Cognito identity, this value must be the ID of the Amazon Cognito identity.
    /// </summary>
    public required string XAmznPrincipal { get; init; }
}
