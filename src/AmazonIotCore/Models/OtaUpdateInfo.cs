using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record OtaUpdateInfo
{
    /// <summary>
    /// The OTA update ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateId")]
    public string? OtaUpdateId { get; init; }

    /// <summary>
    /// The OTA update ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateArn")]
    public string? OtaUpdateArn { get; init; }

    /// <summary>
    /// The date when the OTA update was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date when the OTA update was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// A description of the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The targets of the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    public IReadOnlyList<string>? Targets { get; init; }

    /// <summary>
    /// The protocol used to transfer the OTA update image. Valid values are [HTTP], [MQTT], [HTTP, MQTT]. When both HTTP and MQTT are specified, the target device can choose the protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocols")]
    public IReadOnlyList<Protocol>? Protocols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobExecutionsRolloutConfig")]
    public AwsJobExecutionsRolloutConfig? AwsJobExecutionsRolloutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobPresignedUrlConfig")]
    public AwsJobPresignedUrlConfig? AwsJobPresignedUrlConfig { get; init; }

    /// <summary>
    /// Specifies whether the OTA update will continue to run (CONTINUOUS), or will be complete after all those things specified as targets have completed the OTA update (SNAPSHOT). If continuous, the OTA update may also be run on a thing when a change is detected in a target. For example, an OTA update will run on a thing when the thing is added to a target group, even after the OTA update was completed by all things originally in the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSelection")]
    public TargetSelectionAwsIoTOtaUpdatesApi? TargetSelection { get; init; }

    /// <summary>
    /// A list of files associated with the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateFiles")]
    public IReadOnlyList<OtaUpdateFile>? OtaUpdateFiles { get; init; }

    /// <summary>
    /// The status of the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateStatus")]
    public OtaUpdateStatusOtaUpdateInfo? OtaUpdateStatus { get; init; }

    /// <summary>
    /// The IoT job ID associated with the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobId")]
    public string? AwsIotJobId { get; init; }

    /// <summary>
    /// The IoT job ARN associated with the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobArn")]
    public string? AwsIotJobArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorInfo")]
    public ErrorInfo? ErrorInfo { get; init; }

    /// <summary>
    /// A collection of name/value pairs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalParameters")]
    public IReadOnlyDictionary<string, string>? AdditionalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OtaUpdateInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OtaUpdateId.ValueEquals(other.OtaUpdateId)
            && OtaUpdateArn.ValueEquals(other.OtaUpdateArn)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && Description.ValueEquals(other.Description)
            && Targets.ValueEquals(other.Targets)
            && Protocols.ValueEquals(other.Protocols)
            && AwsJobExecutionsRolloutConfig.ValueEquals(other.AwsJobExecutionsRolloutConfig)
            && AwsJobPresignedUrlConfig.ValueEquals(other.AwsJobPresignedUrlConfig)
            && TargetSelection.ValueEquals(other.TargetSelection)
            && OtaUpdateFiles.ValueEquals(other.OtaUpdateFiles)
            && OtaUpdateStatus.ValueEquals(other.OtaUpdateStatus)
            && AwsIotJobId.ValueEquals(other.AwsIotJobId)
            && AwsIotJobArn.ValueEquals(other.AwsIotJobArn)
            && ErrorInfo.ValueEquals(other.ErrorInfo)
            && AdditionalParameters.ValueEquals(other.AdditionalParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OtaUpdateId);
        hash.AddValue(OtaUpdateArn);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(Description);
        hash.AddValue(Targets);
        hash.AddValue(Protocols);
        hash.AddValue(AwsJobExecutionsRolloutConfig);
        hash.AddValue(AwsJobPresignedUrlConfig);
        hash.AddValue(TargetSelection);
        hash.AddValue(OtaUpdateFiles);
        hash.AddValue(OtaUpdateStatus);
        hash.AddValue(AwsIotJobId);
        hash.AddValue(AwsIotJobArn);
        hash.AddValue(ErrorInfo);
        hash.AddValue(AdditionalParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
