using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the topic rule destination. Valid values are: IN_PROGRESS A topic rule destination was created but has not been confirmed. You can set status to IN_PROGRESS by calling UpdateTopicRuleDestination. Calling UpdateTopicRuleDestination causes a new confirmation challenge to be sent to your confirmation endpoint. ENABLED Confirmation was completed, and traffic to this destination is allowed. You can set status to DISABLED by calling UpdateTopicRuleDestination. DISABLED Confirmation was completed, and traffic to this destination is not allowed. You can set status to ENABLED by calling U
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTDestinationsApi>))]
public sealed class StatusAwsIoTDestinationsApi : OpenStringEnum<StatusAwsIoTDestinationsApi>
{
    private StatusAwsIoTDestinationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTDestinationsApi Enabled = new("ENABLED");

    public static readonly StatusAwsIoTDestinationsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsIoTDestinationsApi Disabled = new("DISABLED");

    public static readonly StatusAwsIoTDestinationsApi Error = new("ERROR");

    public static readonly StatusAwsIoTDestinationsApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onInProgress,
        Func<TResult> onDisabled,
        Func<TResult> onError,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Disabled => onDisabled(),
            _ when this == Error => onError(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onInProgress,
        Action onDisabled,
        Action onError,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == InProgress) onInProgress();
        else if (this == Disabled) onDisabled();
        else if (this == Error) onError();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
