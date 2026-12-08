using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ServiceTypeListDomainConfigurations>))]
public sealed class ServiceTypeListDomainConfigurations : OpenStringEnum<ServiceTypeListDomainConfigurations>
{
    private ServiceTypeListDomainConfigurations(string value) : base(value)
    {
    }

    public static readonly ServiceTypeListDomainConfigurations Data = new("DATA");

    public static readonly ServiceTypeListDomainConfigurations CredentialProvider = new("CREDENTIAL_PROVIDER");

    public static readonly ServiceTypeListDomainConfigurations Jobs = new("JOBS");

    public TResult Match<TResult>(Func<TResult> onData,
        Func<TResult> onCredentialProvider,
        Func<TResult> onJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Data => onData(),
            _ when this == CredentialProvider => onCredentialProvider(),
            _ when this == Jobs => onJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onData, Action onCredentialProvider, Action onJobs, Action<string> otherwise)
    {
        if (this == Data) onData();
        else if (this == CredentialProvider) onCredentialProvider();
        else if (this == Jobs) onJobs();
        else otherwise(Value);
    }
}
