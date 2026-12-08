using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Sets the non-featured participant display mode, to control the aspect ratio of video tiles. VIDEO is 16:9, SQUARE is 1:1, and PORTRAIT is 3:4. Default: VIDEO.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VideoAspectRatio>))]
public sealed class VideoAspectRatio : OpenStringEnum<VideoAspectRatio>
{
    private VideoAspectRatio(string value) : base(value)
    {
    }

    public static readonly VideoAspectRatio Auto = new("AUTO");

    public static readonly VideoAspectRatio Video = new("VIDEO");

    public static readonly VideoAspectRatio Square = new("SQUARE");

    public static readonly VideoAspectRatio Portrait = new("PORTRAIT");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onVideo,
        Func<TResult> onSquare,
        Func<TResult> onPortrait,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Video => onVideo(),
            _ when this == Square => onSquare(),
            _ when this == Portrait => onPortrait(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onVideo, Action onSquare, Action onPortrait, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Video) onVideo();
        else if (this == Square) onSquare();
        else if (this == Portrait) onPortrait();
        else otherwise(Value);
    }
}
