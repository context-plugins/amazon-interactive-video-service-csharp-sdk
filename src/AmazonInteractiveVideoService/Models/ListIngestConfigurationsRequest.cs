using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record ListIngestConfigurationsRequest
{
    /// <summary>
    /// Filters the response list to match the specified stage ARN. Only one filter (by stage ARN or by state) can be used at a time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByStageArn")]
    public string? FilterByStageArn { get; init; }

    /// <summary>
    /// Filters the response list to match the specified state. Only one filter (by stage ARN or by state) can be used at a time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByState")]
    public string? FilterByState { get; init; }

    /// <summary>
    /// The first IngestConfiguration to retrieve. This is used for pagination; see the nextToken response field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Maximum number of results to return. Default: 50.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
