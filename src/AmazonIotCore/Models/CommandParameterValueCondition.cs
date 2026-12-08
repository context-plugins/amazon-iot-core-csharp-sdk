using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CommandParameterValueCondition
{
    /// <summary>
    /// The comparison operator for the command parameter. IN_RANGE, and NOT_IN_RANGE operators include boundary values.
    /// </summary>
    [JsonPropertyName("comparisonOperator")]
    public required ComparisonOperatorAwsIoTCommandsApi ComparisonOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("operand")]
    public required CommandParameterValueComparisonOperand Operand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
