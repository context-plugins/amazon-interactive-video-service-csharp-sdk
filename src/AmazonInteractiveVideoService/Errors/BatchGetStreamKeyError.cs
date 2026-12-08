using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class BatchGetStreamKeyError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ServiceUnavailable> _serviceUnavailableValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private BatchGetStreamKeyError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ServiceUnavailable> serviceUnavailableValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _serviceUnavailableValue = serviceUnavailableValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static BatchGetStreamKeyError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default);

    private static BatchGetStreamKeyError AsServiceUnavailable(ServiceUnavailable value) =>
        new(default, Optional<ServiceUnavailable>.Some(value), default, default);

    private static BatchGetStreamKeyError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static BatchGetStreamKeyError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailable([NotNullWhen(true)] out ServiceUnavailable? value) =>
        _serviceUnavailableValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ServiceUnavailable, TResult> onServiceUnavailable,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetServiceUnavailable(out var serviceUnavailableValue) => onServiceUnavailable(
                serviceUnavailableValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchGetStreamKeyError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ServiceUnavailable> onServiceUnavailable,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetServiceUnavailable(out var serviceUnavailableValue)) onServiceUnavailable(
            serviceUnavailableValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchGetStreamKeyError)} holds no value.");
    }

    private static Task<BatchGetStreamKeyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            503 => response.Json<ServiceUnavailable>().As(AsServiceUnavailable),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchGetStreamKeyError> Response { get; } = new(Create);
}
