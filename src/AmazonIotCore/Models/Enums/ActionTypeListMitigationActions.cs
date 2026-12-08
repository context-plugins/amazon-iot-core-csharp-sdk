using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActionTypeListMitigationActions>))]
public sealed class ActionTypeListMitigationActions : OpenStringEnum<ActionTypeListMitigationActions>
{
    private ActionTypeListMitigationActions(string value) : base(value)
    {
    }

    public static readonly ActionTypeListMitigationActions UpdateDeviceCertificate = new("UPDATE_DEVICE_CERTIFICATE");

    public static readonly ActionTypeListMitigationActions UpdateCaCertificate = new("UPDATE_CA_CERTIFICATE");

    public static readonly ActionTypeListMitigationActions AddThingsToThingGroup = new("ADD_THINGS_TO_THING_GROUP");

    public static readonly ActionTypeListMitigationActions ReplaceDefaultPolicyVersion = new(
        "REPLACE_DEFAULT_POLICY_VERSION");

    public static readonly ActionTypeListMitigationActions EnableIotLogging = new("ENABLE_IOT_LOGGING");

    public static readonly ActionTypeListMitigationActions PublishFindingToSns = new("PUBLISH_FINDING_TO_SNS");

    public TResult Match<TResult>(Func<TResult> onUpdateDeviceCertificate,
        Func<TResult> onUpdateCaCertificate,
        Func<TResult> onAddThingsToThingGroup,
        Func<TResult> onReplaceDefaultPolicyVersion,
        Func<TResult> onEnableIotLogging,
        Func<TResult> onPublishFindingToSns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UpdateDeviceCertificate => onUpdateDeviceCertificate(),
            _ when this == UpdateCaCertificate => onUpdateCaCertificate(),
            _ when this == AddThingsToThingGroup => onAddThingsToThingGroup(),
            _ when this == ReplaceDefaultPolicyVersion => onReplaceDefaultPolicyVersion(),
            _ when this == EnableIotLogging => onEnableIotLogging(),
            _ when this == PublishFindingToSns => onPublishFindingToSns(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdateDeviceCertificate,
        Action onUpdateCaCertificate,
        Action onAddThingsToThingGroup,
        Action onReplaceDefaultPolicyVersion,
        Action onEnableIotLogging,
        Action onPublishFindingToSns,
        Action<string> otherwise)
    {
        if (this == UpdateDeviceCertificate) onUpdateDeviceCertificate();
        else if (this == UpdateCaCertificate) onUpdateCaCertificate();
        else if (this == AddThingsToThingGroup) onAddThingsToThingGroup();
        else if (this == ReplaceDefaultPolicyVersion) onReplaceDefaultPolicyVersion();
        else if (this == EnableIotLogging) onEnableIotLogging();
        else if (this == PublishFindingToSns) onPublishFindingToSns();
        else otherwise(Value);
    }
}
