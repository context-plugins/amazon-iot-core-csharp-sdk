using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core;
using AmazonIotCore.Core.Exceptions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Core.Request;
using AmazonIotCore.Core.Response;
using AmazonIotCore.Errors;
using AmazonIotCore.Models;
using AmazonIotCore.Requests.Jobs;

namespace AmazonIotCore.Api;

public sealed class Jobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Jobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Targets With Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateTargetsWithJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateTargetsWithJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a group with a continuous job. The following criteria must be met: The job must have been created with the targetSelection field set to "CONTINUOUS". The job status must currently be "IN_PROGRESS". The total number of targets associated with a job must not exceed 100. Requires permission to access the AssociateTargetsWithJob action.
    /// </remarks>
    public Task<AssociateTargetsWithJobResponse> AssociateTargetsWithJob(AssociateTargetsWithJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}/targets"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateTargetsWithJobResponse>(),
            AssociateTargetsWithJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Targets With Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateTargetsWithJobResponse"/> of <see cref="AssociateTargetsWithJobError"/> instance.</returns>
    /// <remarks>
    /// Associates a group with a continuous job. The following criteria must be met: The job must have been created with the targetSelection field set to "CONTINUOUS". The job status must currently be "IN_PROGRESS". The total number of targets associated with a job must not exceed 100. Requires permission to access the AssociateTargetsWithJob action.
    /// </remarks>
    public Task<ApiResult<AssociateTargetsWithJobResponse, AssociateTargetsWithJobError>> AssociateTargetsWithJobAsResult(AssociateTargetsWithJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}/targets"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateTargetsWithJobResponse>(),
            AssociateTargetsWithJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a job. Requires permission to access the CancelJob action.
    /// </remarks>
    public Task<CancelJobResponse> CancelJob(CancelJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}/cancel"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelJobResponse>(),
            CancelJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelJobResponse"/> of <see cref="CancelJobError"/> instance.</returns>
    /// <remarks>
    /// Cancels a job. Requires permission to access the CancelJob action.
    /// </remarks>
    public Task<ApiResult<CancelJobResponse, CancelJobError>> CancelJobAsResult(CancelJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}/cancel"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelJobResponse>(),
            CancelJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a job. Requires permission to access the CreateJob action.
    /// </remarks>
    public Task<CreateJobResponse> CreateJob(CreateJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateJobResponse>(),
            CreateJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateJobResponse"/> of <see cref="CreateJobError"/> instance.</returns>
    /// <remarks>
    /// Creates a job. Requires permission to access the CreateJob action.
    /// </remarks>
    public Task<ApiResult<CreateJobResponse, CreateJobError>> CreateJobAsResult(CreateJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateJobResponse>(),
            CreateJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a job and its related job executions. Deleting a job may take time, depending on the number of job executions created for the job and various other factors. While the job is being deleted, the status of the job will be shown as "DELETION_IN_PROGRESS". Attempting to delete or cancel a job whose status is already "DELETION_IN_PROGRESS" will result in an error. Only 10 jobs may have status "DELETION_IN_PROGRESS" at the same time, or a LimitExceededException will occur. Requires permission to access the DeleteJob action.
    /// </remarks>
    public Task<string> DeleteJob(DeleteJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("force", request.Force), new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteJobError"/> instance.</returns>
    /// <remarks>
    /// Deletes a job and its related job executions. Deleting a job may take time, depending on the number of job executions created for the job and various other factors. While the job is being deleted, the status of the job will be shown as "DELETION_IN_PROGRESS". Attempting to delete or cancel a job whose status is already "DELETION_IN_PROGRESS" will result in an error. Only 10 jobs may have status "DELETION_IN_PROGRESS" at the same time, or a LimitExceededException will occur. Requires permission to access the DeleteJob action.
    /// </remarks>
    public Task<ApiResult<string, DeleteJobError>> DeleteJobAsResult(DeleteJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("force", request.Force), new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a job. Requires permission to access the DescribeJob action.
    /// </remarks>
    public Task<DescribeJobResponse> DescribeJob(DescribeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("beforeSubstitution", request.BeforeSubstitution)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobResponse>(),
            DescribeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeJobResponse"/> of <see cref="DescribeJobError"/> instance.</returns>
    /// <remarks>
    /// Describes a job. Requires permission to access the DescribeJob action.
    /// </remarks>
    public Task<ApiResult<DescribeJobResponse, DescribeJobError>> DescribeJobAsResult(DescribeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("beforeSubstitution", request.BeforeSubstitution)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobResponse>(),
            DescribeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeJobExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a job execution. Requires permission to access the DescribeJobExecution action.
    /// </remarks>
    public Task<DescribeJobExecutionResponse> DescribeJobExecution(DescribeJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [new Param("executionNumber", request.ExecutionNumber)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobExecutionResponse>(),
            DescribeJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeJobExecutionResponse"/> of <see cref="DescribeJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Describes a job execution. Requires permission to access the DescribeJobExecution action.
    /// </remarks>
    public Task<ApiResult<DescribeJobExecutionResponse, DescribeJobExecutionError>> DescribeJobExecutionAsResult(DescribeJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [new Param("executionNumber", request.ExecutionNumber)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobExecutionResponse>(),
            DescribeJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job Document
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetJobDocumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobDocumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a job document. Requires permission to access the GetJobDocument action.
    /// </remarks>
    public Task<GetJobDocumentResponse> GetJobDocument(GetJobDocumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}/job-document"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("beforeSubstitution", request.BeforeSubstitution)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobDocumentResponse>(),
            GetJobDocumentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job Document
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetJobDocumentResponse"/> of <see cref="GetJobDocumentError"/> instance.</returns>
    /// <remarks>
    /// Gets a job document. Requires permission to access the GetJobDocument action.
    /// </remarks>
    public Task<ApiResult<GetJobDocumentResponse, GetJobDocumentError>> GetJobDocumentAsResult(GetJobDocumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}/job-document"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("beforeSubstitution", request.BeforeSubstitution)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobDocumentResponse>(),
            GetJobDocumentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobExecutionsForJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobExecutionsForJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the job executions for a job. Requires permission to access the ListJobExecutionsForJob action.
    /// </remarks>
    public Task<ListJobExecutionsForJobResponse> ListJobExecutionsForJob(ListJobExecutionsForJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}/things"),
            [new TemplateParam("jobId", request.JobId)],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForJobResponse>(),
            ListJobExecutionsForJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobExecutionsForJobResponse"/> of <see cref="ListJobExecutionsForJobError"/> instance.</returns>
    /// <remarks>
    /// Lists the job executions for a job. Requires permission to access the ListJobExecutionsForJob action.
    /// </remarks>
    public Task<ApiResult<ListJobExecutionsForJobResponse, ListJobExecutionsForJobError>> ListJobExecutionsForJobAsResult(ListJobExecutionsForJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}/things"),
            [new TemplateParam("jobId", request.JobId)],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForJobResponse>(),
            ListJobExecutionsForJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobExecutionsForThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobExecutionsForThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the job executions for the specified thing. Requires permission to access the ListJobExecutionsForThing action.
    /// </remarks>
    public Task<ListJobExecutionsForThingResponse> ListJobExecutionsForThing(ListJobExecutionsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/jobs"),
            [new TemplateParam("thingName", request.ThingName)],
            [
                new Param("status", request.Status),
                new Param("namespaceId", request.NamespaceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("jobId", request.JobId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForThingResponse>(),
            ListJobExecutionsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobExecutionsForThingResponse"/> of <see cref="ListJobExecutionsForThingError"/> instance.</returns>
    /// <remarks>
    /// Lists the job executions for the specified thing. Requires permission to access the ListJobExecutionsForThing action.
    /// </remarks>
    public Task<ApiResult<ListJobExecutionsForThingResponse, ListJobExecutionsForThingError>> ListJobExecutionsForThingAsResult(ListJobExecutionsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/jobs"),
            [new TemplateParam("thingName", request.ThingName)],
            [
                new Param("status", request.Status),
                new Param("namespaceId", request.NamespaceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("jobId", request.JobId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForThingResponse>(),
            ListJobExecutionsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists jobs. Requires permission to access the ListJobs action.
    /// </remarks>
    public Task<ListJobsResponse> ListJobs(ListJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs"),
            [],
            [
                new Param("status", request.Status),
                new Param("targetSelection", request.TargetSelection),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("thingGroupName", request.ThingGroupName),
                new Param("thingGroupId", request.ThingGroupId),
                new Param("namespaceId", request.NamespaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobsResponse>(),
            ListJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobsResponse"/> of <see cref="ListJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists jobs. Requires permission to access the ListJobs action.
    /// </remarks>
    public Task<ApiResult<ListJobsResponse, ListJobsError>> ListJobsAsResult(ListJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs"),
            [],
            [
                new Param("status", request.Status),
                new Param("targetSelection", request.TargetSelection),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("thingGroupName", request.ThingGroupName),
                new Param("thingGroupId", request.ThingGroupId),
                new Param("namespaceId", request.NamespaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobsResponse>(),
            ListJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Next Pending Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNextPendingJobExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNextPendingJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets and starts the next pending (status IN_PROGRESS or QUEUED) job execution for a thing. Requires permission to access the StartNextPendingJobExecution action.
    /// </remarks>
    public Task<StartNextPendingJobExecutionResponse> StartNextPendingJobExecution(StartNextPendingJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAwsIoTJobsApi("/things/{thingName}/jobs/$next"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNextPendingJobExecutionResponse>(),
            StartNextPendingJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Next Pending Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartNextPendingJobExecutionResponse"/> of <see cref="StartNextPendingJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Gets and starts the next pending (status IN_PROGRESS or QUEUED) job execution for a thing. Requires permission to access the StartNextPendingJobExecution action.
    /// </remarks>
    public Task<ApiResult<StartNextPendingJobExecutionResponse, StartNextPendingJobExecutionError>> StartNextPendingJobExecutionAsResult(StartNextPendingJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.SecondaryAwsIoTJobsApi("/things/{thingName}/jobs/$next"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNextPendingJobExecutionResponse>(),
            StartNextPendingJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates supported fields of the specified job. Requires permission to access the UpdateJob action.
    /// </remarks>
    public Task<string> UpdateJob(UpdateJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateJobError"/> instance.</returns>
    /// <remarks>
    /// Updates supported fields of the specified job. Requires permission to access the UpdateJob action.
    /// </remarks>
    public Task<ApiResult<string, UpdateJobError>> UpdateJobAsResult(UpdateJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateJobExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of a job execution. Requires permission to access the UpdateJobExecution action.
    /// </remarks>
    public Task<UpdateJobExecutionResponse> UpdateJobExecution(UpdateJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAwsIoTJobsApi("/things/{thingName}/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateJobExecutionResponse>(),
            UpdateJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateJobExecutionResponse"/> of <see cref="UpdateJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Updates the status of a job execution. Requires permission to access the UpdateJobExecution action.
    /// </remarks>
    public Task<ApiResult<UpdateJobExecutionResponse, UpdateJobExecutionError>> UpdateJobExecutionAsResult(UpdateJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.SecondaryAwsIoTJobsApi("/things/{thingName}/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateJobExecutionResponse>(),
            UpdateJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
