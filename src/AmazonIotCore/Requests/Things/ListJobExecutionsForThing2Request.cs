using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the ListJobExecutionsForThing2 operation.
/// </summary>
public sealed record ListJobExecutionsForThing2Request
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// An optional filter that lets you search for jobs that have the specified status.
    /// </summary>
    public StatusVariantKeydvk? Status { get; init; }

    /// <summary>
    /// The namespace used to indicate that a job is a customer-managed job. When you specify a value for this parameter, Amazon Web Services IoT Core sends jobs notifications to MQTT topics that contain the value in the following format. $aws/things/THING_NAME/jobs/JOB_ID/notify-namespace-NAMESPACE_ID/ The namespaceId feature is only supported by IoT Greengrass at this time. For more information, see Setting up IoT Greengrass core devices.
    /// </summary>
    public string? NamespaceId { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    public string? JobId { get; init; }
}
