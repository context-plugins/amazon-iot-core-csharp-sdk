using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SidewalkStartImportInfo
{
    /// <summary>
    /// The CSV file contained in an S3 bucket that's used for adding devices to an import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceCreationFile")]
    public string? DeviceCreationFile { get; init; }

    /// <summary>
    /// The IAM role that allows AWS IoT Wireless to access the CSV file in the S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Role")]
    public string? Role { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public SidewalkPositioning? Positioning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
