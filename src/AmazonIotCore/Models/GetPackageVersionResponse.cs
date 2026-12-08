using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetPackageVersionResponse
{
    /// <summary>
    /// The ARN for the package version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageVersionArn")]
    public string? PackageVersionArn { get; init; }

    /// <summary>
    /// The name of the software package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageName")]
    public string? PackageName { get; init; }

    /// <summary>
    /// The name of the package version.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifact")]
    public PackageVersionArtifact? Artifact { get; init; }

    /// <summary>
    /// The status associated to the package version. For more information, see Package version lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetPackageVersionResponse? Status { get; init; }

    /// <summary>
    /// Error reason for a package version failure during creation or update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorReason")]
    public string? ErrorReason { get; init; }

    /// <summary>
    /// The date when the package version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date when the package version was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sbom")]
    public Sbom? Sbom { get; init; }

    /// <summary>
    /// The status of the validation for a new software bill of materials added to a software package version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sbomValidationStatus")]
    public SbomValidationStatusAwsIoTVersionsApi? SbomValidationStatus { get; init; }

    /// <summary>
    /// The inline job document associated with a software package version used for a quick job deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recipe")]
    public string? Recipe { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPackageVersionResponse? other)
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
            && Artifact.ValueEquals(other.Artifact)
            && Status.ValueEquals(other.Status)
            && ErrorReason.ValueEquals(other.ErrorReason)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && Sbom.ValueEquals(other.Sbom)
            && SbomValidationStatus.ValueEquals(other.SbomValidationStatus)
            && Recipe.ValueEquals(other.Recipe)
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
        hash.AddValue(Artifact);
        hash.AddValue(Status);
        hash.AddValue(ErrorReason);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(Sbom);
        hash.AddValue(SbomValidationStatus);
        hash.AddValue(Recipe);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
