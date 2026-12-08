using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class InsertAdBreakError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ChannelNotBroadcasting> _channelNotBroadcastingValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private InsertAdBreakError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ChannelNotBroadcasting> channelNotBroadcastingValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _channelNotBroadcastingValue = channelNotBroadcastingValue;
        _conflictExceptionValue = conflictExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static InsertAdBreakError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static InsertAdBreakError AsChannelNotBroadcasting(ChannelNotBroadcasting value) =>
        new(default, Optional<ChannelNotBroadcasting>.Some(value), default, default, default, default, default);

    private static InsertAdBreakError AsConflictException(ConflictException value) =>
        new(default, default, Optional<ConflictException>.Some(value), default, default, default, default);

    private static InsertAdBreakError AsInternalServerException(InternalServerException value) =>
        new(default, default, default, Optional<InternalServerException>.Some(value), default, default, default);

    private static InsertAdBreakError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static InsertAdBreakError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static InsertAdBreakError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value) =>
        _channelNotBroadcastingValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ChannelNotBroadcasting, TResult> onChannelNotBroadcasting,
        Func<ConflictException, TResult> onConflictException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetChannelNotBroadcasting(out var channelNotBroadcastingValue) => onChannelNotBroadcasting(
                channelNotBroadcastingValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(InsertAdBreakError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ChannelNotBroadcasting> onChannelNotBroadcasting,
        Action<ConflictException> onConflictException,
        Action<InternalServerException> onInternalServerException,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetChannelNotBroadcasting(out var channelNotBroadcastingValue)) onChannelNotBroadcasting(
            channelNotBroadcastingValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(InsertAdBreakError)} holds no value.");
    }

    private static Task<InsertAdBreakError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ChannelNotBroadcasting>().As(AsChannelNotBroadcasting),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InsertAdBreakError> Response { get; } = new(Create);
}
