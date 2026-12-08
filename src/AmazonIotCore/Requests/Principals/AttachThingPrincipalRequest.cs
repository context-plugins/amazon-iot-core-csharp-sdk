using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Principals;

/// <summary>
/// The inputs of the AttachThingPrincipal operation.
/// </summary>
public sealed record AttachThingPrincipalRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The type of the relation you want to specify when you attach a principal to a thing. EXCLUSIVE_THING - Attaches the specified principal to the specified thing, exclusively. The thing will be the only thing that’s attached to the principal. NON_EXCLUSIVE_THING - Attaches the specified principal to the specified thing. Multiple things can be attached to the principal.
    /// </summary>
    public ThingPrincipalTypeVariantDzwner? ThingPrincipalType { get; init; }

    /// <summary>
    /// The principal, which can be a certificate ARN (as returned from the CreateCertificate operation) or an Amazon Cognito ID.
    /// </summary>
    public required string XAmznPrincipal { get; init; }
}
