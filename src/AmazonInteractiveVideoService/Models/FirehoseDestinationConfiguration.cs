using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record FirehoseDestinationConfiguration
{
    /// <summary>
    /// Name of the Amazon Kinesis Firehose delivery stream where chat activity will be logged.
    /// </summary>
    [JsonPropertyName("deliveryStreamName")]
    public required string DeliveryStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
