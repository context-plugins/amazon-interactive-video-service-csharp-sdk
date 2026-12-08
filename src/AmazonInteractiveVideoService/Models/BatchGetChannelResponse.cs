using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record BatchGetChannelResponse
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
    [JsonPropertyName("channels")]
    public IReadOnlyList<Channel>? Channels { get; init; }

    /// <summary>
    /// Each error object is related to a specific ARN in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<BatchError>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetChannelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessControlAllowOrigin.ValueEquals(other.AccessControlAllowOrigin)
            && AccessControlExposeHeaders.ValueEquals(other.AccessControlExposeHeaders)
            && CacheControl.ValueEquals(other.CacheControl)
            && ContentSecurityPolicy.ValueEquals(other.ContentSecurityPolicy)
            && StrictTransportSecurity.ValueEquals(other.StrictTransportSecurity)
            && XContentTypeOptions.ValueEquals(other.XContentTypeOptions)
            && XFrameOptions.ValueEquals(other.XFrameOptions)
            && Channels.ValueEquals(other.Channels)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessControlAllowOrigin);
        hash.AddValue(AccessControlExposeHeaders);
        hash.AddValue(CacheControl);
        hash.AddValue(ContentSecurityPolicy);
        hash.AddValue(StrictTransportSecurity);
        hash.AddValue(XContentTypeOptions);
        hash.AddValue(XFrameOptions);
        hash.AddValue(Channels);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
