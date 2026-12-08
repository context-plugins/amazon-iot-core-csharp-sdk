namespace AmazonIotCore.Requests.Mitigationactions;

/// <summary>
/// The inputs of the DeleteMitigationAction operation.
/// </summary>
public sealed record DeleteMitigationActionRequest
{
    /// <summary>
    /// The name of the mitigation action that you want to delete.
    /// </summary>
    public required string ActionName { get; init; }
}
