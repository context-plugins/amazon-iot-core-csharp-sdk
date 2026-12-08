using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.SecurityProfileBehaviors;

/// <summary>
/// The inputs of the ValidateSecurityProfileBehaviors operation.
/// </summary>
public sealed record ValidateSecurityProfileBehaviorsRequest
{
    public SecurityProfileBehaviorsValidateRequest? Body { get; init; }
}
