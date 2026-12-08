using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Untag;

/// <summary>
/// The inputs of the UntagResource2 operation.
/// </summary>
public sealed record UntagResource2Request
{
    public UntagRequest? Body { get; init; }
}
