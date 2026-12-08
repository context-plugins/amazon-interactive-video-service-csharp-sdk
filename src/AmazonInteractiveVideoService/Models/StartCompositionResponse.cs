using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record StartCompositionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("composition")]
    public Composition? Composition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
