using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class DescribeAccountAuditConfigurationError : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private DescribeAccountAuditConfigurationError(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static DescribeAccountAuditConfigurationError AsInternalFailureException(InternalFailureException value) =>
        new(Optional<InternalFailureException>.Some(value), default, default);

    private static DescribeAccountAuditConfigurationError AsThrottlingException(ThrottlingException value) =>
        new(default, Optional<ThrottlingException>.Some(value), default);

    private static DescribeAccountAuditConfigurationError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DescribeAccountAuditConfigurationError)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeAccountAuditConfigurationError)} holds no value.");
    }

    private static Task<DescribeAccountAuditConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeAccountAuditConfigurationError> Response { get; } = new(Create);
}
