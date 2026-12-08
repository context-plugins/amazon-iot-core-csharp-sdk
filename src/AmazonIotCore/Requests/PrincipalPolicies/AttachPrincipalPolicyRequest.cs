namespace AmazonIotCore.Requests.PrincipalPolicies;

/// <summary>
/// The inputs of the AttachPrincipalPolicy operation.
/// </summary>
public sealed record AttachPrincipalPolicyRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }

    /// <summary>
    /// The principal, which can be a certificate ARN (as returned from the CreateCertificate operation) or an Amazon Cognito ID.
    /// </summary>
    public required string XAmznIotPrincipal { get; init; }
}
