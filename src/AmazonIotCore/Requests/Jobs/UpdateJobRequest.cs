using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the UpdateJob operation.
/// </summary>
public sealed record UpdateJobRequest
{
    /// <summary>
    /// The ID of the job to be updated.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The namespace used to indicate that a job is a customer-managed job. When you specify a value for this parameter, Amazon Web Services IoT Core sends jobs notifications to MQTT topics that contain the value in the following format. $aws/things/THING_NAME/jobs/JOB_ID/notify-namespace-NAMESPACE_ID/ The namespaceId feature is only supported by IoT Greengrass at this time. For more information, see Setting up IoT Greengrass core devices.
    /// </summary>
    public string? NamespaceId { get; init; }

    public JobsRequestUpdateJob? Body { get; init; }
}
