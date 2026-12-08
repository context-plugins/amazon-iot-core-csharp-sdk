using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CommandParameterValueComparisonOperand
{
    /// <summary>
    /// An operand of number value type, defined as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>
    /// A List of operands of numerical value type, defined as strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numbers")]
    public IReadOnlyList<string>? Numbers { get; init; }

    /// <summary>
    /// An operand of string value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("string")]
    public string? String { get; init; }

    /// <summary>
    /// A List of operands of string value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strings")]
    public IReadOnlyList<string>? Strings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberRange")]
    public CommandParameterValueNumberRange? NumberRange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CommandParameterValueComparisonOperand? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Number.ValueEquals(other.Number)
            && Numbers.ValueEquals(other.Numbers)
            && String.ValueEquals(other.String)
            && Strings.ValueEquals(other.Strings)
            && NumberRange.ValueEquals(other.NumberRange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Number);
        hash.AddValue(Numbers);
        hash.AddValue(String);
        hash.AddValue(Strings);
        hash.AddValue(NumberRange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
