namespace AmazonIotCore.Requests.Streams;

/// <summary>
/// The inputs of the ListStreams operation.
/// </summary>
public sealed record ListStreamsRequest
{
    /// <summary>
    /// The maximum number of results to return at a time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to get the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Set to true to return the list of streams in ascending order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }
}
