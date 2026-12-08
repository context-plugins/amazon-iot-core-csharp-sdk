using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the KMS key.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionType>))]
public sealed class EncryptionType : OpenStringEnum<EncryptionType>
{
    private EncryptionType(string value) : base(value)
    {
    }

    public static readonly EncryptionType CustomerManagedKmsKey = new("CUSTOMER_MANAGED_KMS_KEY");

    public static readonly EncryptionType AwsOwnedKmsKey = new("AWS_OWNED_KMS_KEY");

    public TResult Match<TResult>(Func<TResult> onCustomerManagedKmsKey,
        Func<TResult> onAwsOwnedKmsKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerManagedKmsKey => onCustomerManagedKmsKey(),
            _ when this == AwsOwnedKmsKey => onAwsOwnedKmsKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerManagedKmsKey, Action onAwsOwnedKmsKey, Action<string> otherwise)
    {
        if (this == CustomerManagedKmsKey) onCustomerManagedKmsKey();
        else if (this == AwsOwnedKmsKey) onAwsOwnedKmsKey();
        else otherwise(Value);
    }
}
