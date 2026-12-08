using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Defines how video content fits within the participant tile: FILL (stretched), COVER (cropped), or CONTAIN (letterboxed). When not set, videoFillMode defaults to COVER fill mode for participants in the grid and to CONTAIN fill mode for featured participants.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VideoFillMode>))]
public sealed class VideoFillMode : OpenStringEnum<VideoFillMode>
{
    private VideoFillMode(string value) : base(value)
    {
    }

    public static readonly VideoFillMode Fill = new("FILL");

    public static readonly VideoFillMode Cover = new("COVER");

    public static readonly VideoFillMode Contain = new("CONTAIN");

    public TResult Match<TResult>(Func<TResult> onFill,
        Func<TResult> onCover,
        Func<TResult> onContain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fill => onFill(),
            _ when this == Cover => onCover(),
            _ when this == Contain => onContain(),
            _ => otherwise(Value)
        };

    public void Match(Action onFill, Action onCover, Action onContain, Action<string> otherwise)
    {
        if (this == Fill) onFill();
        else if (this == Cover) onCover();
        else if (this == Contain) onContain();
        else otherwise(Value);
    }
}
