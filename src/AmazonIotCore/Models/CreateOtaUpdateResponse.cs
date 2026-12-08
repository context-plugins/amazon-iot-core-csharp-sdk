using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CreateOtaUpdateResponse
{
    /// <summary>
    /// The OTA update ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateId")]
    public string? OtaUpdateId { get; init; }

    /// <summary>
    /// The IoT job ID associated with the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobId")]
    public string? AwsIotJobId { get; init; }

    /// <summary>
    /// The OTA update ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateArn")]
    public string? OtaUpdateArn { get; init; }

    /// <summary>
    /// The IoT job ARN associated with the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobArn")]
    public string? AwsIotJobArn { get; init; }

    /// <summary>
    /// The OTA update status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateStatus")]
    public OtaUpdateStatus? OtaUpdateStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
