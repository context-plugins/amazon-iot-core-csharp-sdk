using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Commands;

/// <summary>
/// The inputs of the ListCommands operation.
/// </summary>
public sealed record ListCommandsRequest
{
    /// <summary>
    /// The maximum number of results to return in this operation. By default, the API returns up to a maximum of 25 results. You can override this default value to return up to a maximum of 100 results for this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The namespace of the command. By default, the API returns all commands that have been created for both AWS-IoT and AWS-IoT-FleetWise namespaces. You can override this default value if you want to return all commands that have been created only for a specific namespace.
    /// </summary>
    public NamespaceListCommands? Namespace { get; init; }

    /// <summary>
    /// A filter that can be used to display the list of commands that have a specific command parameter name.
    /// </summary>
    public string? CommandParameterName { get; init; }

    /// <summary>
    /// Specify whether to list the commands that you have created in the ascending or descending order. By default, the API returns all commands in the descending order based on the time that they were created.
    /// </summary>
    public SortOrderAwsIoTCommandsApi? SortOrder { get; init; }
}
