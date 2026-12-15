using System;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Servers;

public class SecondaryAwsIoTJobsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("region", Production.Region)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://data.jobs.iot.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
