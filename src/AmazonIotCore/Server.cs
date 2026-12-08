using AmazonIotCore.Core.Models;
using AmazonIotCore.Servers;

namespace AmazonIotCore;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
    internal UrlTemplate SecondaryAwsIoTJobsApi(string path) =>
        _options.SecondaryAwsIoTJobsApi.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
    internal UrlTemplate Quaternary(string path) => _options.Quaternary.Resolve(_environment, path);
    internal UrlTemplate Quinary(string path) => _options.Quinary.Resolve(_environment, path);
}
