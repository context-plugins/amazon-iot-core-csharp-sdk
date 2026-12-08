using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.EffectivePolicies;

/// <summary>
/// The inputs of the GetEffectivePolicies operation.
/// </summary>
public sealed record GetEffectivePoliciesRequest
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public string? ThingName { get; init; }

    public EffectivePoliciesRequest? Body { get; init; }
}
