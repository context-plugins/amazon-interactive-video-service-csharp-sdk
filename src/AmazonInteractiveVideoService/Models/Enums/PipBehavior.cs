using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Defines PiP behavior when all participants have left: STATIC (maintains original position/size) or DYNAMIC (expands to full composition). Default: STATIC.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PipBehavior>))]
public sealed class PipBehavior : OpenStringEnum<PipBehavior>
{
    private PipBehavior(string value) : base(value)
    {
    }

    public static readonly PipBehavior Static = new("STATIC");

    public static readonly PipBehavior Dynamic = new("DYNAMIC");

    public TResult Match<TResult>(Func<TResult> onStatic, Func<TResult> onDynamic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Dynamic => onDynamic(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onDynamic, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Dynamic) onDynamic();
        else otherwise(Value);
    }
}
