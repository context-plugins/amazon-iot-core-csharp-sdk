using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record MitigationActionParams
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateDeviceCertificateParams")]
    public UpdateDeviceCertificateParams? UpdateDeviceCertificateParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateCACertificateParams")]
    public UpdateCaCertificateParams? UpdateCaCertificateParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addThingsToThingGroupParams")]
    public AddThingsToThingGroupParams? AddThingsToThingGroupParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replaceDefaultPolicyVersionParams")]
    public ReplaceDefaultPolicyVersionParams? ReplaceDefaultPolicyVersionParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableIoTLoggingParams")]
    public EnableIoTLoggingParams? EnableIoTLoggingParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishFindingToSnsParams")]
    public PublishFindingToSnsParams? PublishFindingToSnsParams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
