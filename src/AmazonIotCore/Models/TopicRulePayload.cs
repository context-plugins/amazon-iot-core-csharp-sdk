using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TopicRulePayload
{
    /// <summary>
    /// The SQL statement used to query the topic. For more information, see IoT SQL Reference in the IoT Developer Guide.
    /// </summary>
    [JsonPropertyName("sql")]
    public required string Sql
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The actions associated with the rule.
    /// </summary>
    [JsonPropertyName("actions")]
    public required IReadOnlyList<ActionModel> Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the rule is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleDisabled")]
    public bool? RuleDisabled { get; init; }

    /// <summary>
    /// The version of the SQL rules engine to use when evaluating the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotSqlVersion")]
    public string? AwsIotSqlVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorAction")]
    public ActionModel? ErrorAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TopicRulePayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sql.ValueEquals(other.Sql)
            && Description.ValueEquals(other.Description)
            && Actions.ValueEquals(other.Actions)
            && RuleDisabled.ValueEquals(other.RuleDisabled)
            && AwsIotSqlVersion.ValueEquals(other.AwsIotSqlVersion)
            && ErrorAction.ValueEquals(other.ErrorAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sql);
        hash.AddValue(Description);
        hash.AddValue(Actions);
        hash.AddValue(RuleDisabled);
        hash.AddValue(AwsIotSqlVersion);
        hash.AddValue(ErrorAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
