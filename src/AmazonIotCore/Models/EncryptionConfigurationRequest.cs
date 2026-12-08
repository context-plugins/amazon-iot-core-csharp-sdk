using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record EncryptionConfigurationRequest
{
    /// <summary>
    /// The type of the KMS key.
    /// </summary>
    [JsonPropertyName("encryptionType")]
    public required EncryptionType EncryptionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the customer managedKMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role assumed by Amazon Web Services IoT Core to call KMS on behalf of the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsAccessRoleArn")]
    public string? KmsAccessRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
