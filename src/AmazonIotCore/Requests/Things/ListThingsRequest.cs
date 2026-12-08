namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the ListThings operation.
/// </summary>
public sealed record ListThingsRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The attribute name used to search for things.
    /// </summary>
    public string? AttributeName { get; init; }

    /// <summary>
    /// The attribute value used to search for things.
    /// </summary>
    public string? AttributeValue { get; init; }

    /// <summary>
    /// The name of the thing type used to search for things.
    /// </summary>
    public string? ThingTypeName { get; init; }

    /// <summary>
    /// When true, the action returns the thing resources with attribute values that start with the attributeValue provided. When false, or not present, the action returns only the thing resources with attribute values that match the entire attributeValue provided.
    /// </summary>
    public bool? UsePrefixAttributeValue { get; init; }
}
