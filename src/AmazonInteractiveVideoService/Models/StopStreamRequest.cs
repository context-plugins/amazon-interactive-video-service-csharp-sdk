using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record StopStreamRequest
{
    /// <summary>
    /// ARN of the channel for which the stream is to be stopped.
    /// </summary>
    [JsonPropertyName("channelArn")]
    public required string ChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
