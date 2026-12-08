using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record S3Detail
{
    /// <summary>
    /// The S3 bucket prefix under which the recording is stored.
    /// </summary>
    [JsonPropertyName("recordingPrefix")]
    public required string RecordingPrefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
