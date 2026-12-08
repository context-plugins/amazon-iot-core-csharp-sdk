namespace AmazonIotCore.Requests.Commands;

/// <summary>
/// The inputs of the DeleteCommand operation.
/// </summary>
public sealed record DeleteCommandRequest
{
    /// <summary>
    /// The unique identifier of the command to be deleted.
    /// </summary>
    public required string CommandId { get; init; }
}
