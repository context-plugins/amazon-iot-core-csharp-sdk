using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The Amazon S3 canned ACL that controls access to the object identified by the object key. For more information, see S3 canned ACLs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CannedAcl>))]
public sealed class CannedAcl : OpenStringEnum<CannedAcl>
{
    private CannedAcl(string value) : base(value)
    {
    }

    public static readonly CannedAcl Private = new("private");

    public static readonly CannedAcl PublicRead = new("public-read");

    public static readonly CannedAcl PublicReadWrite = new("public-read-write");

    public static readonly CannedAcl AwsExecRead = new("aws-exec-read");

    public static readonly CannedAcl AuthenticatedRead = new("authenticated-read");

    public static readonly CannedAcl BucketOwnerRead = new("bucket-owner-read");

    public static readonly CannedAcl BucketOwnerFullControl = new("bucket-owner-full-control");

    public static readonly CannedAcl LogDeliveryWrite = new("log-delivery-write");

    public TResult Match<TResult>(Func<TResult> onPrivate,
        Func<TResult> onPublicRead,
        Func<TResult> onPublicReadWrite,
        Func<TResult> onAwsExecRead,
        Func<TResult> onAuthenticatedRead,
        Func<TResult> onBucketOwnerRead,
        Func<TResult> onBucketOwnerFullControl,
        Func<TResult> onLogDeliveryWrite,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Private => onPrivate(),
            _ when this == PublicRead => onPublicRead(),
            _ when this == PublicReadWrite => onPublicReadWrite(),
            _ when this == AwsExecRead => onAwsExecRead(),
            _ when this == AuthenticatedRead => onAuthenticatedRead(),
            _ when this == BucketOwnerRead => onBucketOwnerRead(),
            _ when this == BucketOwnerFullControl => onBucketOwnerFullControl(),
            _ when this == LogDeliveryWrite => onLogDeliveryWrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivate,
        Action onPublicRead,
        Action onPublicReadWrite,
        Action onAwsExecRead,
        Action onAuthenticatedRead,
        Action onBucketOwnerRead,
        Action onBucketOwnerFullControl,
        Action onLogDeliveryWrite,
        Action<string> otherwise)
    {
        if (this == Private) onPrivate();
        else if (this == PublicRead) onPublicRead();
        else if (this == PublicReadWrite) onPublicReadWrite();
        else if (this == AwsExecRead) onAwsExecRead();
        else if (this == AuthenticatedRead) onAuthenticatedRead();
        else if (this == BucketOwnerRead) onBucketOwnerRead();
        else if (this == BucketOwnerFullControl) onBucketOwnerFullControl();
        else if (this == LogDeliveryWrite) onLogDeliveryWrite();
        else otherwise(Value);
    }
}
