using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.DefaultAuthorizer;

/// <summary>
/// The inputs of the SetDefaultAuthorizer operation.
/// </summary>
public sealed record SetDefaultAuthorizerRequest
{
    public DefaultAuthorizerRequest? Body { get; init; }
}
