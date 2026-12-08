namespace AmazonIotCore.Requests.CommandExecutions;

/// <summary>
/// The inputs of the GetCommandExecution operation.
/// </summary>
public sealed record GetCommandExecutionRequest
{
    /// <summary>
    /// The unique identifier for the command execution. This information is returned as a response of the StartCommandExecution API request.
    /// </summary>
    public required string ExecutionId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the device on which the command execution is being performed.
    /// </summary>
    public required string TargetArn { get; init; }

    /// <summary>
    /// Can be used to specify whether to include the result of the command execution in the GetCommandExecution API response. Your device can use this field to provide additional information about the command execution. You only need to specify this field when using the AWS-IoT namespace.
    /// </summary>
    public bool? IncludeResult { get; init; }
}
