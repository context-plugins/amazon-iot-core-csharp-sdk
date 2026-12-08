using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Mitigationactions;

/// <summary>
/// The inputs of the UpdateMitigationAction operation.
/// </summary>
public sealed record UpdateMitigationActionRequest
{
    /// <summary>
    /// The friendly name for the mitigation action. You cannot change the name by using UpdateMitigationAction. Instead, you must delete and recreate the mitigation action with the new name.
    /// </summary>
    public required string ActionName { get; init; }

    public MitigationactionsActionsRequestUpdateMitigationAction? Body { get; init; }
}
