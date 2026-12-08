using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DescribeBillingGroupResponse
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupName")]
    public string? BillingGroupName { get; init; }

    /// <summary>
    /// The ID of the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupId")]
    public string? BillingGroupId { get; init; }

    /// <summary>
    /// The ARN of the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupArn")]
    public string? BillingGroupArn { get; init; }

    /// <summary>
    /// The version of the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupProperties")]
    public BillingGroupProperties? BillingGroupProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupMetadata")]
    public BillingGroupMetadata? BillingGroupMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
