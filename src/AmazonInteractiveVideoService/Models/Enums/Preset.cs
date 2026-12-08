using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Optional transcode preset for the channel. This is selectable only for ADVANCED_HD and ADVANCED_SD channel types. For those channel types, the default preset is HIGHER_BANDWIDTH_DELIVERY. For other channel types (BASIC and STANDARD), preset is the empty string ("").
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Preset>))]
public sealed class Preset : OpenStringEnum<Preset>
{
    private Preset(string value) : base(value)
    {
    }

    public static readonly Preset HigherBandwidthDelivery = new("HIGHER_BANDWIDTH_DELIVERY");

    public static readonly Preset ConstrainedBandwidthDelivery = new("CONSTRAINED_BANDWIDTH_DELIVERY");

    public TResult Match<TResult>(Func<TResult> onHigherBandwidthDelivery,
        Func<TResult> onConstrainedBandwidthDelivery,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HigherBandwidthDelivery => onHigherBandwidthDelivery(),
            _ when this == ConstrainedBandwidthDelivery => onConstrainedBandwidthDelivery(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigherBandwidthDelivery, Action onConstrainedBandwidthDelivery, Action<string> otherwise)
    {
        if (this == HigherBandwidthDelivery) onHigherBandwidthDelivery();
        else if (this == ConstrainedBandwidthDelivery) onConstrainedBandwidthDelivery();
        else otherwise(Value);
    }
}
