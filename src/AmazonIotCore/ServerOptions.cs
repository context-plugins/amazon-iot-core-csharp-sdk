using AmazonIotCore.Servers;

namespace AmazonIotCore;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public SecondaryAwsIoTJobsApiOptions SecondaryAwsIoTJobsApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
    public QuaternaryOptions Quaternary { get; set; } = new();
    public QuinaryOptions Quinary { get; set; } = new();
}
