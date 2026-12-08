using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.RoleAliases;

/// <summary>
/// The inputs of the CreateRoleAlias operation.
/// </summary>
public sealed record CreateRoleAliasRequest
{
    /// <summary>
    /// The role alias that points to a role ARN. This allows you to change the role without having to update the device.
    /// </summary>
    public required string RoleAlias { get; init; }

    public RoleAliasesRequest? Body { get; init; }
}
