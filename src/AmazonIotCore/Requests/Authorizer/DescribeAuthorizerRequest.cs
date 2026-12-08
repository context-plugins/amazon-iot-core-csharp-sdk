namespace AmazonIotCore.Requests.Authorizer;

/// <summary>
/// The inputs of the DescribeAuthorizer operation.
/// </summary>
public sealed record DescribeAuthorizerRequest
{
    /// <summary>
    /// The name of the authorizer to describe.
    /// </summary>
    public required string AuthorizerName { get; init; }
}
