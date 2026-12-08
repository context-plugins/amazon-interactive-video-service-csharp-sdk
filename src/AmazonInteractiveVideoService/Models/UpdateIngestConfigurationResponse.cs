using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record UpdateIngestConfigurationResponse
{
    /// <summary>
    /// See Access-Control-Allow-Origin in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessControlAllowOrigin")]
    public string? AccessControlAllowOrigin { get; init; }

    /// <summary>
    /// See Access-Control-Expose-Headers in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessControlExposeHeaders")]
    public string? AccessControlExposeHeaders { get; init; }

    /// <summary>
    /// See Cache-Control in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheControl")]
    public string? CacheControl { get; init; }

    /// <summary>
    /// See Content-Security-Policy in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentSecurityPolicy")]
    public string? ContentSecurityPolicy { get; init; }

    /// <summary>
    /// See Strict-Transport-Security in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strictTransportSecurity")]
    public string? StrictTransportSecurity { get; init; }

    /// <summary>
    /// See X-Content-Type-Options in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("xContentTypeOptions")]
    public string? XContentTypeOptions { get; init; }

    /// <summary>
    /// See X-Frame-Options in the MDN Web Docs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("xFrameOptions")]
    public string? XFrameOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestConfiguration")]
    public IvsrealtimeIngestConfiguration? IngestConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
