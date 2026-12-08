using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class UpdateJobExecutionError : ApiError
{
    private readonly Optional<CertificateValidationException> _certificateValidationExceptionValue;

    private readonly Optional<DataJobsIotInvalidStateTransitionException> _dataJobsIotInvalidStateTransitionExceptionValue;

    private readonly Optional<DataJobsIotThrottlingException> _dataJobsIotThrottlingExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private UpdateJobExecutionError(Optional<CertificateValidationException> certificateValidationExceptionValue,
        Optional<DataJobsIotInvalidStateTransitionException> dataJobsIotInvalidStateTransitionExceptionValue,
        Optional<DataJobsIotThrottlingException> dataJobsIotThrottlingExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _certificateValidationExceptionValue = certificateValidationExceptionValue;
        _dataJobsIotInvalidStateTransitionExceptionValue = dataJobsIotInvalidStateTransitionExceptionValue;
        _dataJobsIotThrottlingExceptionValue = dataJobsIotThrottlingExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
    }

    private static UpdateJobExecutionError AsCertificateValidationException(CertificateValidationException value) =>
        new(Optional<CertificateValidationException>.Some(value), default, default, default, default, default);

    private static UpdateJobExecutionError AsDataJobsIotInvalidStateTransitionException(DataJobsIotInvalidStateTransitionException value) =>
        new(
            default,
            Optional<DataJobsIotInvalidStateTransitionException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateJobExecutionError AsDataJobsIotThrottlingException(DataJobsIotThrottlingException value) =>
        new(default, default, Optional<DataJobsIotThrottlingException>.Some(value), default, default, default);

    private static UpdateJobExecutionError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateJobExecutionError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default);

    private static UpdateJobExecutionError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value) =>
        _certificateValidationExceptionValue.TryGetValue(out value);

    public bool TryGetDataJobsIotInvalidStateTransitionException([NotNullWhen(true)] out DataJobsIotInvalidStateTransitionException? value) =>
        _dataJobsIotInvalidStateTransitionExceptionValue.TryGetValue(out value);

    public bool TryGetDataJobsIotThrottlingException([NotNullWhen(true)] out DataJobsIotThrottlingException? value) =>
        _dataJobsIotThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CertificateValidationException, TResult> onCertificateValidationException,
        Func<DataJobsIotInvalidStateTransitionException, TResult> onDataJobsIotInvalidStateTransitionException,
        Func<DataJobsIotThrottlingException, TResult> onDataJobsIotThrottlingException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCertificateValidationException(
                out var certificateValidationExceptionValue) => onCertificateValidationException(
                certificateValidationExceptionValue),
            _ when TryGetDataJobsIotInvalidStateTransitionException(
                out var dataJobsIotInvalidStateTransitionExceptionValue) => onDataJobsIotInvalidStateTransitionException(
                dataJobsIotInvalidStateTransitionExceptionValue),
            _ when TryGetDataJobsIotThrottlingException(
                out var dataJobsIotThrottlingExceptionValue) => onDataJobsIotThrottlingException(
                dataJobsIotThrottlingExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateJobExecutionError)} holds no value.")
        };

    public void Match(Action<CertificateValidationException> onCertificateValidationException,
        Action<DataJobsIotInvalidStateTransitionException> onDataJobsIotInvalidStateTransitionException,
        Action<DataJobsIotThrottlingException> onDataJobsIotThrottlingException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<RawError> otherwise)
    {
        if (TryGetCertificateValidationException(
            out var certificateValidationExceptionValue)) onCertificateValidationException(
            certificateValidationExceptionValue);
        else if (TryGetDataJobsIotInvalidStateTransitionException(
            out var dataJobsIotInvalidStateTransitionExceptionValue)) onDataJobsIotInvalidStateTransitionException(
            dataJobsIotInvalidStateTransitionExceptionValue);
        else if (TryGetDataJobsIotThrottlingException(
            out var dataJobsIotThrottlingExceptionValue)) onDataJobsIotThrottlingException(
            dataJobsIotThrottlingExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateJobExecutionError)} holds no value.");
    }

    private static Task<UpdateJobExecutionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CertificateValidationException>().As(AsCertificateValidationException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<DataJobsIotInvalidStateTransitionException>().As(
                AsDataJobsIotInvalidStateTransitionException),
            429 => response.Json<DataJobsIotThrottlingException>().As(AsDataJobsIotThrottlingException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateJobExecutionError> Response { get; } = new(Create);
}
