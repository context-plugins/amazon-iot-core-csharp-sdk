namespace AmazonIotCore.Requests.Mitigationactions;

/// <summary>
/// The inputs of the DescribeMitigationAction operation.
/// </summary>
public sealed record DescribeMitigationActionRequest
{
    /// <summary>
    /// The friendly name that uniquely identifies the mitigation action.
    /// </summary>
    public required string ActionName { get; init; }
}
