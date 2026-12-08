using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record GetRoomRequest
{
    /// <summary>
    /// Identifier of the room for which the configuration is to be retrieved. Currently this must be an ARN.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
