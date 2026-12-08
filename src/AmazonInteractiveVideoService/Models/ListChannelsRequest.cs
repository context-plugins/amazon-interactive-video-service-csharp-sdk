using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record ListChannelsRequest
{
    /// <summary>
    /// Filters the channel list to match the specified name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByName")]
    public string? FilterByName { get; init; }

    /// <summary>
    /// Filters the channel list to match the specified recording-configuration ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByRecordingConfigurationArn")]
    public string? FilterByRecordingConfigurationArn { get; init; }

    /// <summary>
    /// Filters the channel list to match the specified policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByPlaybackRestrictionPolicyArn")]
    public string? FilterByPlaybackRestrictionPolicyArn { get; init; }

    /// <summary>
    /// Filters the channel list to match the specified ad configuration ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByAdConfigurationArn")]
    public string? FilterByAdConfigurationArn { get; init; }

    /// <summary>
    /// Filters the channel list to match the specified failover-slate-configuration ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterByFailoverSlateConfigurationArn")]
    public string? FilterByFailoverSlateConfigurationArn { get; init; }

    /// <summary>
    /// The first channel to retrieve. This is used for pagination; see the nextToken response field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Maximum number of channels to return. Default: 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
