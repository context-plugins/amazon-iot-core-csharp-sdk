namespace AmazonIotCore.Requests.Authorizer;

/// <summary>
/// The inputs of the DeleteAuthorizer operation.
/// </summary>
public sealed record DeleteAuthorizerRequest
{
    /// <summary>
    /// The name of the authorizer to delete.
    /// </summary>
    public required string AuthorizerName { get; init; }
}
