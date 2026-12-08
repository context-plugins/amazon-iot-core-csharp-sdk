using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AccountDefaultForOperation>))]
public sealed class AccountDefaultForOperation : OpenStringEnum<AccountDefaultForOperation>
{
    private AccountDefaultForOperation(string value) : base(value)
    {
    }

    public static readonly AccountDefaultForOperation CreateCertificateFromCsr = new("CreateCertificateFromCsr");

    public TResult Match<TResult>(Func<TResult> onCreateCertificateFromCsr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateCertificateFromCsr => onCreateCertificateFromCsr(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateCertificateFromCsr, Action<string> otherwise)
    {
        if (this == CreateCertificateFromCsr) onCreateCertificateFromCsr();
        else otherwise(Value);
    }
}
