using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Authorizer;

/// <summary>
/// The inputs of the TestInvokeAuthorizer operation.
/// </summary>
public sealed record TestInvokeAuthorizerRequest
{
    /// <summary>
    /// The custom authorizer name.
    /// </summary>
    public required string AuthorizerName { get; init; }

    public AuthorizerTestRequest? Body { get; init; }
}
