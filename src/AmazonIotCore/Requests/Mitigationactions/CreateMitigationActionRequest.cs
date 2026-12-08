using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Mitigationactions;

/// <summary>
/// The inputs of the CreateMitigationAction operation.
/// </summary>
public sealed record CreateMitigationActionRequest
{
    /// <summary>
    /// A friendly name for the action. Choose a friendly name that accurately describes the action (for example, EnableLoggingAction).
    /// </summary>
    public required string ActionName { get; init; }

    public MitigationactionsActionsRequest? Body { get; init; }
}
