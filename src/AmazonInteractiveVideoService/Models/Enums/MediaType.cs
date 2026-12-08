using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MediaType>))]
public sealed class MediaType : OpenStringEnum<MediaType>
{
    private MediaType(string value) : base(value)
    {
    }

    public static readonly MediaType AudioVideo = new("AUDIO_VIDEO");

    public static readonly MediaType AudioOnly = new("AUDIO_ONLY");

    public static readonly MediaType None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAudioVideo,
        Func<TResult> onAudioOnly,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AudioVideo => onAudioVideo(),
            _ when this == AudioOnly => onAudioOnly(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudioVideo, Action onAudioOnly, Action onNone, Action<string> otherwise)
    {
        if (this == AudioVideo) onAudioVideo();
        else if (this == AudioOnly) onAudioOnly();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
