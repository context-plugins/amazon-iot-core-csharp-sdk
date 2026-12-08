using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the AttachThingPrincipal2 operation.
/// </summary>
public sealed record AttachThingPrincipal2Request
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The type of the relation you want to specify when you attach a principal to a thing. EXCLUSIVE_THING - Attaches the specified principal to the specified thing, exclusively. The thing will be the only thing that’s attached to the principal. NON_EXCLUSIVE_THING - Attaches the specified principal to the specified thing. Multiple things can be attached to the principal.
    /// </summary>
    public ThingPrincipalTypeListThingPrincipalsV2? ThingPrincipalType { get; init; }

    /// <summary>
    /// The principal, which can be a certificate ARN (as returned from the CreateCertificate operation) or an Amazon Cognito ID.
    /// </summary>
    public required string XAmznPrincipal { get; init; }
}
