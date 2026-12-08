namespace AmazonIotCore.Requests.Principals;

/// <summary>
/// The inputs of the DetachThingPrincipal operation.
/// </summary>
public sealed record DetachThingPrincipalRequest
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
