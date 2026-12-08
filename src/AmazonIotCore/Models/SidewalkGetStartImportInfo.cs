using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SidewalkGetStartImportInfo
{
    /// <summary>
    /// List of Sidewalk devices that are added to the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceCreationFileList")]
    public IReadOnlyList<string>? DeviceCreationFileList { get; init; }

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

    public virtual bool Equals(SidewalkGetStartImportInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeviceCreationFileList.ValueEquals(other.DeviceCreationFileList)
            && Role.ValueEquals(other.Role)
            && Positioning.ValueEquals(other.Positioning)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeviceCreationFileList);
        hash.AddValue(Role);
        hash.AddValue(Positioning);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
