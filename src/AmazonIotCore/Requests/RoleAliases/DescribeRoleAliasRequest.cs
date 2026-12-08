namespace AmazonIotCore.Requests.RoleAliases;

/// <summary>
/// The inputs of the DescribeRoleAlias operation.
/// </summary>
public sealed record DescribeRoleAliasRequest
{
    /// <summary>
    /// The role alias to describe.
    /// </summary>
    public required string RoleAlias { get; init; }
}
