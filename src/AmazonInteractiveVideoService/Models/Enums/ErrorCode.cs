using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// If the event is an error event, the error code is provided to give insight into the specific error that occurred. If the event is not an error event, this field is null. B_FRAME_PRESENT — The participant's stream includes B-frames. For details, see IVS RTMP Publishing. BITRATE_EXCEEDED — The participant exceeded the maximum supported bitrate. For details, see Service Quotas. INSUFFICIENT_CAPABILITIES — The participant tried to take an action that the participant’s token is not allowed to do. For details on participant capabilities, see the capabilities field in CreateParticipantToken. INTERNAL
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode InsufficientCapabilities = new("INSUFFICIENT_CAPABILITIES");

    public static readonly ErrorCode QuotaExceeded = new("QUOTA_EXCEEDED");

    public static readonly ErrorCode PublisherNotFound = new("PUBLISHER_NOT_FOUND");

    public static readonly ErrorCode BitrateExceeded = new("BITRATE_EXCEEDED");

    public static readonly ErrorCode ResolutionExceeded = new("RESOLUTION_EXCEEDED");

    public static readonly ErrorCode StreamDurationExceeded = new("STREAM_DURATION_EXCEEDED");

    public static readonly ErrorCode InvalidAudioCodec = new("INVALID_AUDIO_CODEC");

    public static readonly ErrorCode InvalidVideoCodec = new("INVALID_VIDEO_CODEC");

    public static readonly ErrorCode InvalidProtocol = new("INVALID_PROTOCOL");

    public static readonly ErrorCode InvalidStreamKey = new("INVALID_STREAM_KEY");

    public static readonly ErrorCode ReuseOfStreamKey = new("REUSE_OF_STREAM_KEY");

    public static readonly ErrorCode BFramePresent = new("B_FRAME_PRESENT");

    public static readonly ErrorCode InvalidInput = new("INVALID_INPUT");

    public static readonly ErrorCode InternalServerException = new("INTERNAL_SERVER_EXCEPTION");

    public TResult Match<TResult>(Func<TResult> onInsufficientCapabilities,
        Func<TResult> onQuotaExceeded,
        Func<TResult> onPublisherNotFound,
        Func<TResult> onBitrateExceeded,
        Func<TResult> onResolutionExceeded,
        Func<TResult> onStreamDurationExceeded,
        Func<TResult> onInvalidAudioCodec,
        Func<TResult> onInvalidVideoCodec,
        Func<TResult> onInvalidProtocol,
        Func<TResult> onInvalidStreamKey,
        Func<TResult> onReuseOfStreamKey,
        Func<TResult> onBFramePresent,
        Func<TResult> onInvalidInput,
        Func<TResult> onInternalServerException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InsufficientCapabilities => onInsufficientCapabilities(),
            _ when this == QuotaExceeded => onQuotaExceeded(),
            _ when this == PublisherNotFound => onPublisherNotFound(),
            _ when this == BitrateExceeded => onBitrateExceeded(),
            _ when this == ResolutionExceeded => onResolutionExceeded(),
            _ when this == StreamDurationExceeded => onStreamDurationExceeded(),
            _ when this == InvalidAudioCodec => onInvalidAudioCodec(),
            _ when this == InvalidVideoCodec => onInvalidVideoCodec(),
            _ when this == InvalidProtocol => onInvalidProtocol(),
            _ when this == InvalidStreamKey => onInvalidStreamKey(),
            _ when this == ReuseOfStreamKey => onReuseOfStreamKey(),
            _ when this == BFramePresent => onBFramePresent(),
            _ when this == InvalidInput => onInvalidInput(),
            _ when this == InternalServerException => onInternalServerException(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsufficientCapabilities,
        Action onQuotaExceeded,
        Action onPublisherNotFound,
        Action onBitrateExceeded,
        Action onResolutionExceeded,
        Action onStreamDurationExceeded,
        Action onInvalidAudioCodec,
        Action onInvalidVideoCodec,
        Action onInvalidProtocol,
        Action onInvalidStreamKey,
        Action onReuseOfStreamKey,
        Action onBFramePresent,
        Action onInvalidInput,
        Action onInternalServerException,
        Action<string> otherwise)
    {
        if (this == InsufficientCapabilities) onInsufficientCapabilities();
        else if (this == QuotaExceeded) onQuotaExceeded();
        else if (this == PublisherNotFound) onPublisherNotFound();
        else if (this == BitrateExceeded) onBitrateExceeded();
        else if (this == ResolutionExceeded) onResolutionExceeded();
        else if (this == StreamDurationExceeded) onStreamDurationExceeded();
        else if (this == InvalidAudioCodec) onInvalidAudioCodec();
        else if (this == InvalidVideoCodec) onInvalidVideoCodec();
        else if (this == InvalidProtocol) onInvalidProtocol();
        else if (this == InvalidStreamKey) onInvalidStreamKey();
        else if (this == ReuseOfStreamKey) onReuseOfStreamKey();
        else if (this == BFramePresent) onBFramePresent();
        else if (this == InvalidInput) onInvalidInput();
        else if (this == InternalServerException) onInternalServerException();
        else otherwise(Value);
    }
}
