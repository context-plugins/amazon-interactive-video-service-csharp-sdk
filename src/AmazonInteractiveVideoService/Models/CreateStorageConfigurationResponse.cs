using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record CreateStorageConfigurationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfiguration? StorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
