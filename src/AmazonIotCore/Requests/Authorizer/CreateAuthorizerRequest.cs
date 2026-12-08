using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Authorizer;

/// <summary>
/// The inputs of the CreateAuthorizer operation.
/// </summary>
public sealed record CreateAuthorizerRequest
{
    /// <summary>
    /// The authorizer name.
    /// </summary>
    public required string AuthorizerName { get; init; }

    public AuthorizerRequest? Body { get; init; }
}
