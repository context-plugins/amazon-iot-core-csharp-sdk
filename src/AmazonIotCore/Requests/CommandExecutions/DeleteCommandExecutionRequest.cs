namespace AmazonIotCore.Requests.CommandExecutions;

/// <summary>
/// The inputs of the DeleteCommandExecution operation.
/// </summary>
public sealed record DeleteCommandExecutionRequest
{
    /// <summary>
    /// The unique identifier of the command execution that you want to delete from your account.
    /// </summary>
    public required string ExecutionId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the target device for which you want to delete command executions.
    /// </summary>
    public required string TargetArn { get; init; }
}
