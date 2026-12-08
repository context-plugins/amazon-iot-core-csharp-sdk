using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LambdaAction
{
    /// <summary>
    /// The ARN of the Lambda function.
    /// </summary>
    [JsonPropertyName("functionArn")]
    public required string FunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
