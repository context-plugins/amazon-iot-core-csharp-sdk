namespace AmazonIotCore.Requests.PrincipalPolicies;

/// <summary>
/// The inputs of the ListPrincipalPolicies operation.
/// </summary>
public sealed record ListPrincipalPoliciesRequest
{
    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// The result page size.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// Specifies the order for results. If true, results are returned in ascending creation order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    /// <summary>
    /// The principal. Valid principals are CertificateArn (arn:aws:iot:region:accountId:cert/certificateId), thingGroupArn (arn:aws:iot:region:accountId:thinggroup/groupName) and CognitoId (region:id).
    /// </summary>
    public required string XAmznIotPrincipal { get; init; }
}
