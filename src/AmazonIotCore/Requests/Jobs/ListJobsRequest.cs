using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the ListJobs operation.
/// </summary>
public sealed record ListJobsRequest
{
    /// <summary>
    /// An optional filter that lets you search for jobs that have the specified status.
    /// </summary>
    public StatusListJobs? Status { get; init; }

    /// <summary>
    /// Specifies whether the job will continue to run (CONTINUOUS), or will be complete after all those things specified as targets have completed the job (SNAPSHOT). If continuous, the job may also be run on a thing when a change is detected in a target. For example, a job will run on a thing when the thing is added to a target group, even after the job was completed by all things originally in the group. We recommend that you use continuous jobs instead of snapshot jobs for dynamic thing group targets. By using continuous jobs, devices that join the group receive the job execution even after the jo
    /// </summary>
    public TargetSelectionListJobs? TargetSelection { get; init; }

    /// <summary>
    /// The maximum number of results to return per request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// A filter that limits the returned jobs to those for the specified group.
    /// </summary>
    public string? ThingGroupName { get; init; }

    /// <summary>
    /// A filter that limits the returned jobs to those for the specified group.
    /// </summary>
    public string? ThingGroupId { get; init; }

    /// <summary>
    /// The namespace used to indicate that a job is a customer-managed job. When you specify a value for this parameter, Amazon Web Services IoT Core sends jobs notifications to MQTT topics that contain the value in the following format. $aws/things/THING_NAME/jobs/JOB_ID/notify-namespace-NAMESPACE_ID/ The namespaceId feature is only supported by IoT Greengrass at this time. For more information, see Setting up IoT Greengrass core devices.
    /// </summary>
    public string? NamespaceId { get; init; }
}
