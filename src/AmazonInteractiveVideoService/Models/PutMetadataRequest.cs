using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record PutMetadataRequest
{
    /// <summary>
    /// ARN of the channel into which metadata is inserted. This channel must have an active stream.
    /// </summary>
    [JsonPropertyName("channelArn")]
    public required string ChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metadata to insert into the stream. Maximum: 1 KB per request.
    /// </summary>
    [JsonPropertyName("metadata")]
    public required string Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
