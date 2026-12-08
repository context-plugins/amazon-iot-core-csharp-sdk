using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SuiteRunConfiguration
{
    [JsonPropertyName("primaryDevice")]
    public required DeviceUnderTest PrimaryDevice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sets test case list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectedTestList")]
    public IReadOnlyList<string>? SelectedTestList { get; init; }

    /// <summary>
    /// TRUE if multiple test suites run in parallel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parallelRun")]
    public bool? ParallelRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SuiteRunConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryDevice.ValueEquals(other.PrimaryDevice)
            && SelectedTestList.ValueEquals(other.SelectedTestList)
            && ParallelRun.ValueEquals(other.ParallelRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryDevice);
        hash.AddValue(SelectedTestList);
        hash.AddValue(ParallelRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
