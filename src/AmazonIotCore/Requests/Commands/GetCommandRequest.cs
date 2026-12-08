namespace AmazonIotCore.Requests.Commands;

/// <summary>
/// The inputs of the GetCommand operation.
/// </summary>
public sealed record GetCommandRequest
{
    /// <summary>
    /// The unique identifier of the command for which you want to retrieve information.
    /// </summary>
    public required string CommandId { get; init; }
}
