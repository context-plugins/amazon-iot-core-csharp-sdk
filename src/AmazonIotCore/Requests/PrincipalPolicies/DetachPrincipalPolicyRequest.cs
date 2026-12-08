namespace AmazonIotCore.Requests.PrincipalPolicies;

/// <summary>
/// The inputs of the DetachPrincipalPolicy operation.
/// </summary>
public sealed record DetachPrincipalPolicyRequest
{
    /// <summary>
    /// The name of the policy to detach.
    /// </summary>
    public required string PolicyName { get; init; }

    /// <summary>
    /// The principal. Valid principals are CertificateArn (arn:aws:iot:region:accountId:cert/certificateId), thingGroupArn (arn:aws:iot:region:accountId:thinggroup/groupName) and CognitoId (region:id).
    /// </summary>
    public required string XAmznIotPrincipal { get; init; }
}
