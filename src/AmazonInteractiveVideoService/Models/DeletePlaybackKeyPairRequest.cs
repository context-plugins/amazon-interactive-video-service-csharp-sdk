using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record DeletePlaybackKeyPairRequest
{
    /// <summary>
    /// ARN of the key pair to be deleted.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
