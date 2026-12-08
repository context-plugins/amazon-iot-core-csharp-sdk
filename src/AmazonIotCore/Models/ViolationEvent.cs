using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ViolationEvent
{
    /// <summary>
    /// The ID of the violation event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationId")]
    public string? ViolationId { get; init; }

    /// <summary>
    /// The name of the thing responsible for the violation event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The name of the security profile whose behavior was violated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    public string? SecurityProfileName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behavior")]
    public Behavior? Behavior { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricValue")]
    public MetricValue? MetricValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventAdditionalInfo")]
    public ViolationEventAdditionalInfo? ViolationEventAdditionalInfo { get; init; }

    /// <summary>
    /// The type of violation event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventType")]
    public ViolationEventType? ViolationEventType { get; init; }

    /// <summary>
    /// The verification state of the violation (detect alarm).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationState")]
    public VerificationState? VerificationState { get; init; }

    /// <summary>
    /// The description of the verification state of the violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationStateDescription")]
    public string? VerificationStateDescription { get; init; }

    /// <summary>
    /// The time the violation event occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventTime")]
    public DateTimeOffset? ViolationEventTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
