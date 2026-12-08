using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ActiveViolation
{
    /// <summary>
    /// The ID of the active violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationId")]
    public string? ViolationId { get; init; }

    /// <summary>
    /// The name of the thing responsible for the active violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The security profile with the behavior is in violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    public string? SecurityProfileName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behavior")]
    public Behavior? Behavior { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastViolationValue")]
    public MetricValue? LastViolationValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventAdditionalInfo")]
    public ViolationEventAdditionalInfo? ViolationEventAdditionalInfo { get; init; }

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
    /// The time the most recent violation occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastViolationTime")]
    public DateTimeOffset? LastViolationTime { get; init; }

    /// <summary>
    /// The time the violation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationStartTime")]
    public DateTimeOffset? ViolationStartTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
