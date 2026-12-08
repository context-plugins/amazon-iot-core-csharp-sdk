using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CreatePackageVersionResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageVersionArn")]
    public string? PackageVersionArn { get; init; }

    /// <summary>
    /// The name of the associated software package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageName")]
    public string? PackageName { get; init; }

    /// <summary>
    /// The name of the new package version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionName")]
    public string? VersionName { get; init; }

    /// <summary>
    /// The package version description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Metadata that were added to the package version that can be used to define a package version’s configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the package version. For more information, see Package version lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsIoTVersionsApi? Status { get; init; }

    /// <summary>
    /// Error reason for a package version failure during creation or update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorReason")]
    public string? ErrorReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePackageVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageVersionArn.ValueEquals(other.PackageVersionArn)
            && PackageName.ValueEquals(other.PackageName)
            && VersionName.ValueEquals(other.VersionName)
            && Description.ValueEquals(other.Description)
            && Attributes.ValueEquals(other.Attributes)
            && Status.ValueEquals(other.Status)
            && ErrorReason.ValueEquals(other.ErrorReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageVersionArn);
        hash.AddValue(PackageName);
        hash.AddValue(VersionName);
        hash.AddValue(Description);
        hash.AddValue(Attributes);
        hash.AddValue(Status);
        hash.AddValue(ErrorReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
