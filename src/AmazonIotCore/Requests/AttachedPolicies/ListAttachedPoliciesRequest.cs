namespace AmazonIotCore.Requests.AttachedPolicies;

/// <summary>
/// The inputs of the ListAttachedPolicies operation.
/// </summary>
public sealed record ListAttachedPoliciesRequest
{
    /// <summary>
    /// The group or principal for which the policies will be listed. Valid principals are CertificateArn (arn:aws:iot:region:accountId:cert/certificateId), thingGroupArn (arn:aws:iot:region:accountId:thinggroup/groupName) and CognitoId (region:id).
    /// </summary>
    public required string Target { get; init; }

    /// <summary>
    /// When true, recursively list attached policies.
    /// </summary>
    public bool? Recursive { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public int? PageSize { get; init; }
}
