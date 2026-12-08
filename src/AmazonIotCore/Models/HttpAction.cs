using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record HttpAction
{
    /// <summary>
    /// The endpoint URL. If substitution templates are used in the URL, you must also specify a confirmationUrl. If this is a new destination, a new TopicRuleDestination is created if possible.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL to which IoT sends a confirmation message. The value of the confirmation URL must be a prefix of the endpoint URL. If you do not specify a confirmation URL IoT uses the endpoint URL as the confirmation URL. If you use substitution templates in the confirmationUrl, you must create and enable topic rule destinations that match each possible value of the substitution template before traffic is allowed to your endpoint URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationUrl")]
    public string? ConfirmationUrl { get; init; }

    /// <summary>
    /// The HTTP headers to send with the message data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyList<HttpActionHeader>? Headers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auth")]
    public HttpAuthorization? Auth { get; init; }

    /// <summary>
    /// Whether to process the HTTP action messages into a single request. Value can be true or false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBatching")]
    public bool? EnableBatching { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchConfig")]
    public BatchConfig? BatchConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HttpAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && ConfirmationUrl.ValueEquals(other.ConfirmationUrl)
            && Headers.ValueEquals(other.Headers)
            && Auth.ValueEquals(other.Auth)
            && EnableBatching.ValueEquals(other.EnableBatching)
            && BatchConfig.ValueEquals(other.BatchConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(ConfirmationUrl);
        hash.AddValue(Headers);
        hash.AddValue(Auth);
        hash.AddValue(EnableBatching);
        hash.AddValue(BatchConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
