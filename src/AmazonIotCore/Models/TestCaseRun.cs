using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record TestCaseRun
{
    /// <summary>
    /// Provides the test case run ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testCaseRunId")]
    public string? TestCaseRunId { get; init; }

    /// <summary>
    /// Provides the test case run definition ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testCaseDefinitionId")]
    public string? TestCaseDefinitionId { get; init; }

    /// <summary>
    /// Provides the test case run definition name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testCaseDefinitionName")]
    public string? TestCaseDefinitionName { get; init; }

    /// <summary>
    /// Provides the test case run status. Status is one of the following: PASS: Test passed. FAIL: Test failed. PENDING: Test has not started running but is scheduled. RUNNING: Test is running. STOPPING: Test is performing cleanup steps. You will see this status only if you stop a suite run. STOPPED Test is stopped. You will see this status only if you stop a suite run. PASS_WITH_WARNINGS: Test passed with warnings. ERORR: Test faced an error when running due to an internal issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsIoTSuiterunsApi? Status { get; init; }

    /// <summary>
    /// Provides test case run start time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Provides test case run end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Provides test case run log URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logUrl")]
    public string? LogUrl { get; init; }

    /// <summary>
    /// Provides test case run warnings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warnings")]
    public string? Warnings { get; init; }

    /// <summary>
    /// Provides test case run failure result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failure")]
    public string? Failure { get; init; }

    /// <summary>
    /// Provides the test scenarios for the test case run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testScenarios")]
    public IReadOnlyList<TestCaseScenario>? TestScenarios { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestCaseRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestCaseRunId.ValueEquals(other.TestCaseRunId)
            && TestCaseDefinitionId.ValueEquals(other.TestCaseDefinitionId)
            && TestCaseDefinitionName.ValueEquals(other.TestCaseDefinitionName)
            && Status.ValueEquals(other.Status)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && LogUrl.ValueEquals(other.LogUrl)
            && Warnings.ValueEquals(other.Warnings)
            && Failure.ValueEquals(other.Failure)
            && TestScenarios.ValueEquals(other.TestScenarios)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestCaseRunId);
        hash.AddValue(TestCaseDefinitionId);
        hash.AddValue(TestCaseDefinitionName);
        hash.AddValue(Status);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(LogUrl);
        hash.AddValue(Warnings);
        hash.AddValue(Failure);
        hash.AddValue(TestScenarios);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
