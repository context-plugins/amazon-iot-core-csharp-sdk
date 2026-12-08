using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Commands;

/// <summary>
/// The inputs of the UpdateCommand operation.
/// </summary>
public sealed record UpdateCommandRequest
{
    /// <summary>
    /// The unique identifier of the command to be updated.
    /// </summary>
    public required string CommandId { get; init; }

    public CommandsRequestUpdateCommand? Body { get; init; }
}
