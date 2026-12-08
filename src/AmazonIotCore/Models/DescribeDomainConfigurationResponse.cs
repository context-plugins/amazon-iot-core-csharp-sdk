using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DescribeDomainConfigurationResponse
{
    /// <summary>
    /// The name of the domain configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationName")]
    public string? DomainConfigurationName { get; init; }

    /// <summary>
    /// The ARN of the domain configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationArn")]
    public string? DomainConfigurationArn { get; init; }

    /// <summary>
    /// The name of the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// A list containing summary information about the server certificate included in the domain configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificates")]
    public IReadOnlyList<ServerCertificateSummary>? ServerCertificates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfig")]
    public AuthorizerConfig? AuthorizerConfig { get; init; }

    /// <summary>
    /// A Boolean value that specifies the current state of the domain configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationStatus")]
    public DomainConfigurationStatus? DomainConfigurationStatus { get; init; }

    /// <summary>
    /// The type of service delivered by the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceType")]
    public ServiceType? ServiceType { get; init; }

    /// <summary>
    /// The type of the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainType")]
    public DomainType? DomainType { get; init; }

    /// <summary>
    /// The date and time the domain configuration's status was last changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatusChangeDate")]
    public DateTimeOffset? LastStatusChangeDate { get; init; }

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

    public virtual bool Equals(DescribeDomainConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainConfigurationName.ValueEquals(other.DomainConfigurationName)
            && DomainConfigurationArn.ValueEquals(other.DomainConfigurationArn)
            && DomainName.ValueEquals(other.DomainName)
            && ServerCertificates.ValueEquals(other.ServerCertificates)
            && AuthorizerConfig.ValueEquals(other.AuthorizerConfig)
            && DomainConfigurationStatus.ValueEquals(other.DomainConfigurationStatus)
            && ServiceType.ValueEquals(other.ServiceType)
            && DomainType.ValueEquals(other.DomainType)
            && LastStatusChangeDate.ValueEquals(other.LastStatusChangeDate)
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
        hash.AddValue(DomainConfigurationName);
        hash.AddValue(DomainConfigurationArn);
        hash.AddValue(DomainName);
        hash.AddValue(ServerCertificates);
        hash.AddValue(AuthorizerConfig);
        hash.AddValue(DomainConfigurationStatus);
        hash.AddValue(ServiceType);
        hash.AddValue(DomainType);
        hash.AddValue(LastStatusChangeDate);
        hash.AddValue(TlsConfig);
        hash.AddValue(ServerCertificateConfig);
        hash.AddValue(AuthenticationType);
        hash.AddValue(ApplicationProtocol);
        hash.AddValue(ClientCertificateConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
