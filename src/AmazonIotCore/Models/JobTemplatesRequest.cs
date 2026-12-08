using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record JobTemplatesRequest
{
    /// <summary>
    /// The ARN of the job to use as the basis for the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobArn")]
    public string? JobArn { get; init; }

    /// <summary>
    /// An S3 link, or S3 object URL, to the job document. The link is an Amazon S3 object URL and is required if you don't specify a value for document. For example, --document-source https://s3.region-code.amazonaws.com/example-firmware/device-firmware.1.0 For more information, see Methods for accessing a bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentSource")]
    public string? DocumentSource { get; init; }

    /// <summary>
    /// The job document. Required if you don't specify a value for documentSource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    public string? Document { get; init; }

    /// <summary>
    /// A description of the job document.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    /// <summary>
    /// Metadata that can be used to manage the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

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

    public virtual bool Equals(JobTemplatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && DocumentSource.ValueEquals(other.DocumentSource)
            && Document.ValueEquals(other.Document)
            && Description.ValueEquals(other.Description)
            && PresignedUrlConfig.ValueEquals(other.PresignedUrlConfig)
            && JobExecutionsRolloutConfig.ValueEquals(other.JobExecutionsRolloutConfig)
            && AbortConfig.ValueEquals(other.AbortConfig)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && Tags.ValueEquals(other.Tags)
            && JobExecutionsRetryConfig.ValueEquals(other.JobExecutionsRetryConfig)
            && MaintenanceWindows.ValueEquals(other.MaintenanceWindows)
            && DestinationPackageVersions.ValueEquals(other.DestinationPackageVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(DocumentSource);
        hash.AddValue(Document);
        hash.AddValue(Description);
        hash.AddValue(PresignedUrlConfig);
        hash.AddValue(JobExecutionsRolloutConfig);
        hash.AddValue(AbortConfig);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(Tags);
        hash.AddValue(JobExecutionsRetryConfig);
        hash.AddValue(MaintenanceWindows);
        hash.AddValue(DestinationPackageVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
