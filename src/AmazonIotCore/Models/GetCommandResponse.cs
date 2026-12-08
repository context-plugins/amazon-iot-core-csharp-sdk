using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetCommandResponse
{
    /// <summary>
    /// The unique identifier of the command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commandId")]
    public string? CommandId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the command. For example, arn:aws:iot:::command/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commandArn")]
    public string? CommandArn { get; init; }

    /// <summary>
    /// The namespace of the command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public Namespace? Namespace { get; init; }

    /// <summary>
    /// The user-friendly name in the console for the command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// A short text description of the command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of parameters for the command created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mandatoryParameters")]
    public IReadOnlyList<CommandParameter>? MandatoryParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payload")]
    public CommandPayload? Payload { get; init; }

    /// <summary>
    /// The payload template for the dynamic command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadTemplate")]
    public string? PayloadTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preprocessor")]
    public CommandPreprocessor? Preprocessor { get; init; }

    /// <summary>
    /// The IAM role that you provided when creating the command with AWS-IoT-FleetWise as the namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The timestamp, when the command was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp, when the command was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// Indicates whether the command has been deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecated")]
    public bool? Deprecated { get; init; }

    /// <summary>
    /// Indicates whether the command is being deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingDeletion")]
    public bool? PendingDeletion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCommandResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CommandId.ValueEquals(other.CommandId)
            && CommandArn.ValueEquals(other.CommandArn)
            && Namespace.ValueEquals(other.Namespace)
            && DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && MandatoryParameters.ValueEquals(other.MandatoryParameters)
            && Payload.ValueEquals(other.Payload)
            && PayloadTemplate.ValueEquals(other.PayloadTemplate)
            && Preprocessor.ValueEquals(other.Preprocessor)
            && RoleArn.ValueEquals(other.RoleArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Deprecated.ValueEquals(other.Deprecated)
            && PendingDeletion.ValueEquals(other.PendingDeletion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CommandId);
        hash.AddValue(CommandArn);
        hash.AddValue(Namespace);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(MandatoryParameters);
        hash.AddValue(Payload);
        hash.AddValue(PayloadTemplate);
        hash.AddValue(Preprocessor);
        hash.AddValue(RoleArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Deprecated);
        hash.AddValue(PendingDeletion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
