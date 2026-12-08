using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Indicates the desired resolution of recorded thumbnails. Thumbnails are recorded at the selected resolution if the corresponding rendition is available during the stream; otherwise, they are recorded at source resolution. For more information about resolution values and their corresponding height and width dimensions, see Auto-Record to Amazon S3. Default: Null (source resolution is returned).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Resolution>))]
public sealed class Resolution : OpenStringEnum<Resolution>
{
    private Resolution(string value) : base(value)
    {
    }

    public static readonly Resolution Sd = new("SD");

    public static readonly Resolution Hd = new("HD");

    public static readonly Resolution FullHd = new("FULL_HD");

    public static readonly Resolution LowestResolution = new("LOWEST_RESOLUTION");

    public TResult Match<TResult>(Func<TResult> onSd,
        Func<TResult> onHd,
        Func<TResult> onFullHd,
        Func<TResult> onLowestResolution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sd => onSd(),
            _ when this == Hd => onHd(),
            _ when this == FullHd => onFullHd(),
            _ when this == LowestResolution => onLowestResolution(),
            _ => otherwise(Value)
        };

    public void Match(Action onSd, Action onHd, Action onFullHd, Action onLowestResolution, Action<string> otherwise)
    {
        if (this == Sd) onSd();
        else if (this == Hd) onHd();
        else if (this == FullHd) onFullHd();
        else if (this == LowestResolution) onLowestResolution();
        else otherwise(Value);
    }
}
