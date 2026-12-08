using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.RoleAliases;

/// <summary>
/// The inputs of the UpdateRoleAlias operation.
/// </summary>
public sealed record UpdateRoleAliasRequest
{
    /// <summary>
    /// The role alias to update.
    /// </summary>
    public required string RoleAlias { get; init; }

    public RoleAliasesRequestUpdateRoleAlias? Body { get; init; }
}
