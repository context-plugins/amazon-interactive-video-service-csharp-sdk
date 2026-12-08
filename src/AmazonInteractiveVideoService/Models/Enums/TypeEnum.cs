using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Channel type, which determines the allowable resolution and bitrate. If you exceed the allowable input resolution or bitrate, the stream probably will disconnect immediately. Default: STANDARD. For details, see Channel Types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Basic = new("BASIC");

    public static readonly TypeEnum Standard = new("STANDARD");

    public static readonly TypeEnum AdvancedSd = new("ADVANCED_SD");

    public static readonly TypeEnum AdvancedHd = new("ADVANCED_HD");

    public TResult Match<TResult>(Func<TResult> onBasic,
        Func<TResult> onStandard,
        Func<TResult> onAdvancedSd,
        Func<TResult> onAdvancedHd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Standard => onStandard(),
            _ when this == AdvancedSd => onAdvancedSd(),
            _ when this == AdvancedHd => onAdvancedHd(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic,
        Action onStandard,
        Action onAdvancedSd,
        Action onAdvancedHd,
        Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Standard) onStandard();
        else if (this == AdvancedSd) onAdvancedSd();
        else if (this == AdvancedHd) onAdvancedHd();
        else otherwise(Value);
    }
}
