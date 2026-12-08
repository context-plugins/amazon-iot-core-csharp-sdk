using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The dynamic thing group status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTThingGroupsApi>))]
public sealed class StatusAwsIoTThingGroupsApi : OpenStringEnum<StatusAwsIoTThingGroupsApi>
{
    private StatusAwsIoTThingGroupsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTThingGroupsApi Active = new("ACTIVE");

    public static readonly StatusAwsIoTThingGroupsApi Building = new("BUILDING");

    public static readonly StatusAwsIoTThingGroupsApi Rebuilding = new("REBUILDING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onBuilding,
        Func<TResult> onRebuilding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Building => onBuilding(),
            _ when this == Rebuilding => onRebuilding(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onBuilding, Action onRebuilding, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Building) onBuilding();
        else if (this == Rebuilding) onRebuilding();
        else otherwise(Value);
    }
}
