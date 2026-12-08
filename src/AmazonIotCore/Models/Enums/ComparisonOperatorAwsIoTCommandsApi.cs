using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The comparison operator for the command parameter. IN_RANGE, and NOT_IN_RANGE operators include boundary values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperatorAwsIoTCommandsApi>))]
public sealed class ComparisonOperatorAwsIoTCommandsApi : OpenStringEnum<ComparisonOperatorAwsIoTCommandsApi>
{
    private ComparisonOperatorAwsIoTCommandsApi(string value) : base(value)
    {
    }

    public static readonly ComparisonOperatorAwsIoTCommandsApi EqualsMember = new("EQUALS");

    public static readonly ComparisonOperatorAwsIoTCommandsApi NotEquals = new("NOT_EQUALS");

    public static readonly ComparisonOperatorAwsIoTCommandsApi LessThan = new("LESS_THAN");

    public static readonly ComparisonOperatorAwsIoTCommandsApi LessThanEquals = new("LESS_THAN_EQUALS");

    public static readonly ComparisonOperatorAwsIoTCommandsApi GreaterThan = new("GREATER_THAN");

    public static readonly ComparisonOperatorAwsIoTCommandsApi GreaterThanEquals = new("GREATER_THAN_EQUALS");

    public static readonly ComparisonOperatorAwsIoTCommandsApi InSet = new("IN_SET");

    public static readonly ComparisonOperatorAwsIoTCommandsApi NotInSet = new("NOT_IN_SET");

    public static readonly ComparisonOperatorAwsIoTCommandsApi InRange = new("IN_RANGE");

    public static readonly ComparisonOperatorAwsIoTCommandsApi NotInRange = new("NOT_IN_RANGE");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onNotEquals,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanEquals,
        Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanEquals,
        Func<TResult> onInSet,
        Func<TResult> onNotInSet,
        Func<TResult> onInRange,
        Func<TResult> onNotInRange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == NotEquals => onNotEquals(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanEquals => onLessThanEquals(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanEquals => onGreaterThanEquals(),
            _ when this == InSet => onInSet(),
            _ when this == NotInSet => onNotInSet(),
            _ when this == InRange => onInRange(),
            _ when this == NotInRange => onNotInRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember,
        Action onNotEquals,
        Action onLessThan,
        Action onLessThanEquals,
        Action onGreaterThan,
        Action onGreaterThanEquals,
        Action onInSet,
        Action onNotInSet,
        Action onInRange,
        Action onNotInRange,
        Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == NotEquals) onNotEquals();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanEquals) onLessThanEquals();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanEquals) onGreaterThanEquals();
        else if (this == InSet) onInSet();
        else if (this == NotInSet) onNotInSet();
        else if (this == InRange) onInRange();
        else if (this == NotInRange) onNotInRange();
        else otherwise(Value);
    }
}
