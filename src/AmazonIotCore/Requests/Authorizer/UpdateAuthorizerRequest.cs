using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Authorizer;

/// <summary>
/// The inputs of the UpdateAuthorizer operation.
/// </summary>
public sealed record UpdateAuthorizerRequest
{
    /// <summary>
    /// The authorizer name.
    /// </summary>
    public required string AuthorizerName { get; init; }

    public AuthorizerRequestUpdateAuthorizer? Body { get; init; }
}
