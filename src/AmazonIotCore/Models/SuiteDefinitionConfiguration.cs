using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SuiteDefinitionConfiguration
{
    /// <summary>
    /// Gets the suite definition name. This is a required parameter.
    /// </summary>
    [JsonPropertyName("suiteDefinitionName")]
    public required string SuiteDefinitionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets the devices configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("devices")]
    public IReadOnlyList<DeviceUnderTest>? Devices { get; init; }

    /// <summary>
    /// Gets the tests intended for qualification in a suite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intendedForQualification")]
    public bool? IntendedForQualification { get; init; }

    /// <summary>
    /// Verifies if the test suite is a long duration test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isLongDurationTest")]
    public bool? IsLongDurationTest { get; init; }

    /// <summary>
    /// Gets the test suite root group. This is a required parameter. For updating or creating the latest qualification suite, if intendedForQualification is set to true, rootGroup can be an empty string. If intendedForQualification is false, rootGroup cannot be an empty string. If rootGroup is empty, and intendedForQualification is set to true, all the qualification tests are included, and the configuration is default. For a qualification suite, the minimum length is 0, and the maximum is 2048. For a non-qualification suite, the minimum length is 1, and the maximum is 2048.
    /// </summary>
    [JsonPropertyName("rootGroup")]
    public required string RootGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets the device permission ARN. This is a required parameter.
    /// </summary>
    [JsonPropertyName("devicePermissionRoleArn")]
    public required string DevicePermissionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sets the MQTT protocol that is configured in the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public ProtocolAwsIoTSuitedefinitionsApi? Protocol { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SuiteDefinitionConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuiteDefinitionName.ValueEquals(other.SuiteDefinitionName)
            && Devices.ValueEquals(other.Devices)
            && IntendedForQualification.ValueEquals(other.IntendedForQualification)
            && IsLongDurationTest.ValueEquals(other.IsLongDurationTest)
            && RootGroup.ValueEquals(other.RootGroup)
            && DevicePermissionRoleArn.ValueEquals(other.DevicePermissionRoleArn)
            && Protocol.ValueEquals(other.Protocol)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuiteDefinitionName);
        hash.AddValue(Devices);
        hash.AddValue(IntendedForQualification);
        hash.AddValue(IsLongDurationTest);
        hash.AddValue(RootGroup);
        hash.AddValue(DevicePermissionRoleArn);
        hash.AddValue(Protocol);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
