using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DomainConfigurationsRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// The ARNs of the certificates that IoT passes to the device during the TLS handshake. Currently you can specify only one certificate ARN. This value is not required for Amazon Web Services-managed domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificateArns")]
    public IReadOnlyList<string>? ServerCertificateArns { get; init; }

    /// <summary>
    /// The certificate used to validate the server certificate and prove domain name ownership. This certificate must be signed by a public certificate authority. This value is not required for Amazon Web Services-managed domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationCertificateArn")]
    public string? ValidationCertificateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfig")]
    public AuthorizerConfig? AuthorizerConfig { get; init; }

    /// <summary>
    /// The type of service delivered by the endpoint. Amazon Web Services IoT Core currently supports only the DATA service type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceType")]
    public ServiceTypeDomainConfigurationsRequest? ServiceType { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the domain configuration. For URI Request parameters use format: ...key1=value1&amp;key2=value2... For the CLI command-line parameter use format: &amp;&amp;tags "key1=value1&amp;key2=value2..." For the cli-input-json file use format: "tags": "key1=value1&amp;key2=value2..."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tlsConfig")]
    public TlsConfig? TlsConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificateConfig")]
    public ServerCertificateConfig? ServerCertificateConfig { get; init; }

    /// <summary>
    /// An enumerated string that speciﬁes the authentication type. CUSTOM_AUTH_X509 - Use custom authentication and authorization with additional details from the X.509 client certificate. CUSTOM_AUTH - Use custom authentication and authorization. For more information, see Custom authentication and authorization. AWS_X509 - Use X.509 client certificates without custom authentication and authorization. For more information, see X.509 client certificates. AWS_SIGV4 - Use Amazon Web Services Signature Version 4. For more information, see IAM users, groups, and roles. DEFAULT - Use a combination of port
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authenticationType")]
    public AuthenticationType? AuthenticationType { get; init; }

    /// <summary>
    /// An enumerated string that speciﬁes the application-layer protocol. SECURE_MQTT - MQTT over TLS. MQTT_WSS - MQTT over WebSocket. HTTPS - HTTP over TLS. DEFAULT - Use a combination of port and Application Layer Protocol Negotiation (ALPN) to specify application_layer protocol. For more information, see Device communication protocols.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationProtocol")]
    public ApplicationProtocol? ApplicationProtocol { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientCertificateConfig")]
    public ClientCertificateConfig? ClientCertificateConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainConfigurationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && ServerCertificateArns.ValueEquals(other.ServerCertificateArns)
            && ValidationCertificateArn.ValueEquals(other.ValidationCertificateArn)
            && AuthorizerConfig.ValueEquals(other.AuthorizerConfig)
            && ServiceType.ValueEquals(other.ServiceType)
            && Tags.ValueEquals(other.Tags)
            && TlsConfig.ValueEquals(other.TlsConfig)
            && ServerCertificateConfig.ValueEquals(other.ServerCertificateConfig)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && ApplicationProtocol.ValueEquals(other.ApplicationProtocol)
            && ClientCertificateConfig.ValueEquals(other.ClientCertificateConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(ServerCertificateArns);
        hash.AddValue(ValidationCertificateArn);
        hash.AddValue(AuthorizerConfig);
        hash.AddValue(ServiceType);
        hash.AddValue(Tags);
        hash.AddValue(TlsConfig);
        hash.AddValue(ServerCertificateConfig);
        hash.AddValue(AuthenticationType);
        hash.AddValue(ApplicationProtocol);
        hash.AddValue(ClientCertificateConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
