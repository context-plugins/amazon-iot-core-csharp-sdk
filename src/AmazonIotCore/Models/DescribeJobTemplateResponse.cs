using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DescribeJobTemplateResponse
{
    /// <summary>
    /// The ARN of the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateArn")]
    public string? JobTemplateArn { get; init; }

    /// <summary>
    /// The unique identifier of the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateId")]
    public string? JobTemplateId { get; init; }

    /// <summary>
    /// A description of the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An S3 link to the job document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentSource")]
    public string? DocumentSource { get; init; }

    /// <summary>
    /// The job document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    public string? Document { get; init; }

    /// <summary>
    /// The time, in seconds since the epoch, when the job template was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("presignedUrlConfig")]
    public PresignedUrlConfig? PresignedUrlConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRolloutConfig")]
    public JobExecutionsRolloutConfig? JobExecutionsRolloutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("abortConfig")]
    public AbortConfig? AbortConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfig")]
    public TimeoutConfig? TimeoutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRetryConfig")]
    public JobExecutionsRetryConfig? JobExecutionsRetryConfig { get; init; }

    /// <summary>
    /// Allows you to configure an optional maintenance window for the rollout of a job document to all devices in the target group for a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maintenanceWindows")]
    public IReadOnlyList<MaintenanceWindow>? MaintenanceWindows { get; init; }

    /// <summary>
    /// The package version Amazon Resource Names (ARNs) that are installed on the device when the job successfully completes. The package version must be in either the Published or Deprecated state when the job deploys. For more information, see Package version lifecycle. Note:The following Length Constraints relates to a single ARN. Up to 25 package version ARNs are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationPackageVersions")]
    public IReadOnlyList<string>? DestinationPackageVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeJobTemplateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobTemplateArn.ValueEquals(other.JobTemplateArn)
            && JobTemplateId.ValueEquals(other.JobTemplateId)
            && Description.ValueEquals(other.Description)
            && DocumentSource.ValueEquals(other.DocumentSource)
            && Document.ValueEquals(other.Document)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && PresignedUrlConfig.ValueEquals(other.PresignedUrlConfig)
            && JobExecutionsRolloutConfig.ValueEquals(other.JobExecutionsRolloutConfig)
            && AbortConfig.ValueEquals(other.AbortConfig)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && JobExecutionsRetryConfig.ValueEquals(other.JobExecutionsRetryConfig)
            && MaintenanceWindows.ValueEquals(other.MaintenanceWindows)
            && DestinationPackageVersions.ValueEquals(other.DestinationPackageVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobTemplateArn);
        hash.AddValue(JobTemplateId);
        hash.AddValue(Description);
        hash.AddValue(DocumentSource);
        hash.AddValue(Document);
        hash.AddValue(CreatedAt);
        hash.AddValue(PresignedUrlConfig);
        hash.AddValue(JobExecutionsRolloutConfig);
        hash.AddValue(AbortConfig);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(JobExecutionsRetryConfig);
        hash.AddValue(MaintenanceWindows);
        hash.AddValue(DestinationPackageVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
