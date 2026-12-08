using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The onboarding status of the Sidewalk device in the import task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OnboardingStatus>))]
public sealed class OnboardingStatus : OpenStringEnum<OnboardingStatus>
{
    private OnboardingStatus(string value) : base(value)
    {
    }

    public static readonly OnboardingStatus Initialized = new("INITIALIZED");

    public static readonly OnboardingStatus Pending = new("PENDING");

    public static readonly OnboardingStatus Onboarded = new("ONBOARDED");

    public static readonly OnboardingStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInitialized,
        Func<TResult> onPending,
        Func<TResult> onOnboarded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initialized => onInitialized(),
            _ when this == Pending => onPending(),
            _ when this == Onboarded => onOnboarded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitialized,
        Action onPending,
        Action onOnboarded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Initialized) onInitialized();
        else if (this == Pending) onPending();
        else if (this == Onboarded) onOnboarded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
