using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record RevokeConnectionTokenRequest
{
    /// <summary>
    /// The ID of the connection token to revoke.
    /// </summary>
    [JsonPropertyName("tokenId")]
    public required string TokenId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
