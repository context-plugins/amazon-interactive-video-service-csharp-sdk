using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class StopStreamError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ChannelNotBroadcasting> _channelNotBroadcastingValue;

    private readonly Optional<StreamUnavailable> _streamUnavailableValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private StopStreamError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ChannelNotBroadcasting> channelNotBroadcastingValue,
        Optional<StreamUnavailable> streamUnavailableValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _channelNotBroadcastingValue = channelNotBroadcastingValue;
        _streamUnavailableValue = streamUnavailableValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static StopStreamError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static StopStreamError AsChannelNotBroadcasting(ChannelNotBroadcasting value) =>
        new(default, Optional<ChannelNotBroadcasting>.Some(value), default, default, default);

    private static StopStreamError AsStreamUnavailable(StreamUnavailable value) =>
        new(default, default, Optional<StreamUnavailable>.Some(value), default, default);

    private static StopStreamError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static StopStreamError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value) =>
        _channelNotBroadcastingValue.TryGetValue(out value);

    public bool TryGetStreamUnavailable([NotNullWhen(true)] out StreamUnavailable? value) =>
        _streamUnavailableValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ChannelNotBroadcasting, TResult> onChannelNotBroadcasting,
        Func<StreamUnavailable, TResult> onStreamUnavailable,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetChannelNotBroadcasting(out var channelNotBroadcastingValue) => onChannelNotBroadcasting(
                channelNotBroadcastingValue),
            _ when TryGetStreamUnavailable(out var streamUnavailableValue) => onStreamUnavailable(
                streamUnavailableValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StopStreamError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ChannelNotBroadcasting> onChannelNotBroadcasting,
        Action<StreamUnavailable> onStreamUnavailable,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetChannelNotBroadcasting(out var channelNotBroadcastingValue)) onChannelNotBroadcasting(
            channelNotBroadcastingValue);
        else if (TryGetStreamUnavailable(out var streamUnavailableValue)) onStreamUnavailable(streamUnavailableValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StopStreamError)} holds no value.");
    }

    private static Task<StopStreamError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ChannelNotBroadcasting>().As(AsChannelNotBroadcasting),
            503 => response.Json<StreamUnavailable>().As(AsStreamUnavailable),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StopStreamError> Response { get; } = new(Create);
}
