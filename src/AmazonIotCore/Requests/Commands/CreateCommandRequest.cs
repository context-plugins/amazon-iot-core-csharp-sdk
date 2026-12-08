using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Commands;

/// <summary>
/// The inputs of the CreateCommand operation.
/// </summary>
public sealed record CreateCommandRequest
{
    /// <summary>
    /// A unique identifier for the command. We recommend using UUID. Alpha-numeric characters, hyphens, and underscores are valid for use here.
    /// </summary>
    public required string CommandId { get; init; }

    public CommandsRequest? Body { get; init; }
}
