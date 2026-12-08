using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Named shadow indexing mode. Valid values are: ON – Your thing index contains named shadow. To enable thing named shadow indexing, namedShadowIndexingMode must not be set to OFF. OFF - Named shadow indexing is disabled. For more information about Shadows, see IoT Device Shadow service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NamedShadowIndexingMode>))]
public sealed class NamedShadowIndexingMode : OpenStringEnum<NamedShadowIndexingMode>
{
    private NamedShadowIndexingMode(string value) : base(value)
    {
    }

    public static readonly NamedShadowIndexingMode Off = new("OFF");

    public static readonly NamedShadowIndexingMode On = new("ON");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onOn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == On => onOn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onOn, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == On) onOn();
        else otherwise(Value);
    }
}
