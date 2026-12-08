using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type you define in a provisioning template. You can create a template with only one type. You can't change the template type after its creation. The default value is FLEET_PROVISIONING. For more information about provisioning template, see: Provisioning template.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIoTProvisioningTemplatesApi>))]
public sealed class TypeAwsIoTProvisioningTemplatesApi : OpenStringEnum<TypeAwsIoTProvisioningTemplatesApi>
{
    private TypeAwsIoTProvisioningTemplatesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIoTProvisioningTemplatesApi FleetProvisioning = new("FLEET_PROVISIONING");

    public static readonly TypeAwsIoTProvisioningTemplatesApi Jitp = new("JITP");

    public TResult Match<TResult>(Func<TResult> onFleetProvisioning,
        Func<TResult> onJitp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FleetProvisioning => onFleetProvisioning(),
            _ when this == Jitp => onJitp(),
            _ => otherwise(Value)
        };

    public void Match(Action onFleetProvisioning, Action onJitp, Action<string> otherwise)
    {
        if (this == FleetProvisioning) onFleetProvisioning();
        else if (this == Jitp) onJitp();
        else otherwise(Value);
    }
}
