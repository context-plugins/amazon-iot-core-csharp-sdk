using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SuiteDefinitionInformation
{
    /// <summary>
    /// Suite definition ID of the test suite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionId")]
    public string? SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite name of the test suite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionName")]
    public string? SuiteDefinitionName { get; init; }

    /// <summary>
    /// Specifies the devices that are under test for the test suite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultDevices")]
    public IReadOnlyList<DeviceUnderTest>? DefaultDevices { get; init; }

    /// <summary>
    /// Specifies if the test suite is intended for qualification.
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
    /// Gets the MQTT protocol that is configured in the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public ProtocolSuiteDefinitionInformation? Protocol { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the test suite was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SuiteDefinitionInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuiteDefinitionId.ValueEquals(other.SuiteDefinitionId)
            && SuiteDefinitionName.ValueEquals(other.SuiteDefinitionName)
            && DefaultDevices.ValueEquals(other.DefaultDevices)
            && IntendedForQualification.ValueEquals(other.IntendedForQualification)
            && IsLongDurationTest.ValueEquals(other.IsLongDurationTest)
            && Protocol.ValueEquals(other.Protocol)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuiteDefinitionId);
        hash.AddValue(SuiteDefinitionName);
        hash.AddValue(DefaultDevices);
        hash.AddValue(IntendedForQualification);
        hash.AddValue(IsLongDurationTest);
        hash.AddValue(Protocol);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
