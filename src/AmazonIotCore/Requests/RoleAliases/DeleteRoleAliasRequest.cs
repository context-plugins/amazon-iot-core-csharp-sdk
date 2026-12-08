namespace AmazonIotCore.Requests.RoleAliases;

/// <summary>
/// The inputs of the DeleteRoleAlias operation.
/// </summary>
public sealed record DeleteRoleAliasRequest
{
    /// <summary>
    /// The role alias to delete.
    /// </summary>
    public required string RoleAlias { get; init; }
}
