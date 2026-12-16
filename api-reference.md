# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonInteractiveVideoServiceClient](src/AmazonInteractiveVideoService/AmazonInteractiveVideoServiceClient.cs)

## Batchgetchannel

> Source: [Batchgetchannel](src/AmazonInteractiveVideoService/Api/Batchgetchannel.cs)

<details>
<summary><code>Task&lt;BatchGetChannelResponse&gt; BatchGetChannel(BatchGetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs GetChannel on multiple ARNs simultaneously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Batchgetchannel.BatchGetChannel(new BatchGetChannelOperationRequest());
    // TODO: Handle 'response' of type BatchGetChannelResponse
}
catch (ApiException<BatchGetChannelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Batchgetchannel.BatchGetChannelAsResult(new BatchGetChannelOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetChannelOperationRequest](src/AmazonInteractiveVideoService/Requests/Batchgetchannel/BatchGetChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetChannelResponse](src/AmazonInteractiveVideoService/Models/BatchGetChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[BatchGetChannelError](src/AmazonInteractiveVideoService/Errors/BatchGetChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetChannelResponse, BatchGetChannelError&gt;&gt; BatchGetChannelAsResult(BatchGetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Batchgetstreamkey

> Source: [Batchgetstreamkey](src/AmazonInteractiveVideoService/Api/Batchgetstreamkey.cs)

<details>
<summary><code>Task&lt;BatchGetStreamKeyResponse&gt; BatchGetStreamKey(BatchGetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs GetStreamKey on multiple ARNs simultaneously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Batchgetstreamkey.BatchGetStreamKey(new BatchGetStreamKeyOperationRequest());
    // TODO: Handle 'response' of type BatchGetStreamKeyResponse
}
catch (ApiException<BatchGetStreamKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Batchgetstreamkey.BatchGetStreamKeyAsResult(new BatchGetStreamKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetStreamKeyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetStreamKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Batchgetstreamkey/BatchGetStreamKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetStreamKeyResponse](src/AmazonInteractiveVideoService/Models/BatchGetStreamKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[BatchGetStreamKeyError](src/AmazonInteractiveVideoService/Errors/BatchGetStreamKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetStreamKeyResponse, BatchGetStreamKeyError&gt;&gt; BatchGetStreamKeyAsResult(BatchGetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Batchstartviewersessionrevocation

> Source: [Batchstartviewersessionrevocation](src/AmazonInteractiveVideoService/Api/Batchstartviewersessionrevocation.cs)

<details>
<summary><code>Task&lt;BatchStartViewerSessionRevocationResponse&gt; BatchStartViewerSessionRevocation(BatchStartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs StartViewerSessionRevocation on multiple channel ARN and viewer ID pairs simultaneously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Batchstartviewersessionrevocation.BatchStartViewerSessionRevocation(
        new BatchStartViewerSessionRevocationOperationRequest());
    // TODO: Handle 'response' of type BatchStartViewerSessionRevocationResponse
}
catch (ApiException<BatchStartViewerSessionRevocationApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Batchstartviewersessionrevocation.BatchStartViewerSessionRevocationAsResult(
    new BatchStartViewerSessionRevocationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchStartViewerSessionRevocationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchStartViewerSessionRevocationOperationRequest](src/AmazonInteractiveVideoService/Requests/Batchstartviewersessionrevocation/BatchStartViewerSessionRevocationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchStartViewerSessionRevocationResponse](src/AmazonInteractiveVideoService/Models/BatchStartViewerSessionRevocationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[BatchStartViewerSessionRevocationApiError](src/AmazonInteractiveVideoService/Errors/BatchStartViewerSessionRevocationApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchStartViewerSessionRevocationResponse, BatchStartViewerSessionRevocationApiError&gt;&gt; BatchStartViewerSessionRevocationAsResult(BatchStartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Createchannel

> Source: [Createchannel](src/AmazonInteractiveVideoService/Api/Createchannel.cs)

<details>
<summary><code>Task&lt;CreateChannelResponse&gt; CreateChannel(CreateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new channel and an associated stream key to start streaming.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Createchannel.CreateChannel(new CreateChannelOperationRequest());
    // TODO: Handle 'response' of type CreateChannelResponse
}
catch (ApiException<CreateChannelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Createchannel.CreateChannelAsResult(new CreateChannelOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateChannelOperationRequest](src/AmazonInteractiveVideoService/Requests/Createchannel/CreateChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateChannelResponse](src/AmazonInteractiveVideoService/Models/CreateChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateChannelError](src/AmazonInteractiveVideoService/Errors/CreateChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateChannelResponse, CreateChannelError&gt;&gt; CreateChannelAsResult(CreateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Createrecordingconfiguration

> Source: [Createrecordingconfiguration](src/AmazonInteractiveVideoService/Api/Createrecordingconfiguration.cs)

<details>
<summary><code>Task&lt;CreateRecordingConfigurationResponse&gt; CreateRecordingConfiguration(CreateRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new recording configuration, used to enable recording to Amazon S3. Known issue: In the us-east-1 region, if you use the Amazon Web Services CLI to create a recording configuration, it returns success even if the S3 bucket is in a different region. In this case, the state of the recording configuration is CREATE_FAILED (instead of ACTIVE). (In other regions, the CLI correctly returns failure if the bucket is in a different region.) Workaround: Ensure that your S3 bucket is in the same region as the recording configuration. If you create a recording configuration in a different region as your S3 bucket, delete that recording configuration and create a new one with an S3 bucket from the correct region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Createrecordingconfiguration.CreateRecordingConfiguration(
        new CreateRecordingConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateRecordingConfigurationResponse
}
catch (ApiException<CreateRecordingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Createrecordingconfiguration.CreateRecordingConfigurationAsResult(
    new CreateRecordingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRecordingConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRecordingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Createrecordingconfiguration/CreateRecordingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRecordingConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateRecordingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateRecordingConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateRecordingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRecordingConfigurationResponse, CreateRecordingConfigurationError&gt;&gt; CreateRecordingConfigurationAsResult(CreateRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Createstreamkey

> Source: [Createstreamkey](src/AmazonInteractiveVideoService/Api/Createstreamkey.cs)

<details>
<summary><code>Task&lt;CreateStreamKeyResponse&gt; CreateStreamKey(CreateStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a stream key, used to initiate a stream, for the specified channel ARN. Note that CreateChannel creates a stream key. If you subsequently use CreateStreamKey on the same channel, it will fail because a stream key already exists and there is a limit of 1 stream key per channel. To reset the stream key on a channel, use DeleteStreamKey and then CreateStreamKey.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Createstreamkey.CreateStreamKey(new CreateStreamKeyOperationRequest());
    // TODO: Handle 'response' of type CreateStreamKeyResponse
}
catch (ApiException<CreateStreamKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Createstreamkey.CreateStreamKeyAsResult(new CreateStreamKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateStreamKeyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Createstreamkey/CreateStreamKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamKeyResponse](src/AmazonInteractiveVideoService/Models/CreateStreamKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateStreamKeyError](src/AmazonInteractiveVideoService/Errors/CreateStreamKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateStreamKeyResponse, CreateStreamKeyError&gt;&gt; CreateStreamKeyAsResult(CreateStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deletechannel

> Source: [Deletechannel](src/AmazonInteractiveVideoService/Api/Deletechannel.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteChannel(DeleteChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified channel and its associated stream keys. If you try to delete a live channel, you will get an error (409 ConflictException). To delete a channel that is live, call StopStream, wait for the Amazon EventBridge "Stream End" event (to verify that the stream's state is no longer Live), then call DeleteChannel. (See Using EventBridge with Amazon IVS.)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deletechannel.DeleteChannel(new DeleteChannelOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteChannelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deletechannel.DeleteChannelAsResult(new DeleteChannelOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteChannelOperationRequest](src/AmazonInteractiveVideoService/Requests/Deletechannel/DeleteChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteChannelError](src/AmazonInteractiveVideoService/Errors/DeleteChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteChannelError&gt;&gt; DeleteChannelAsResult(DeleteChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deleteplaybackkeypair

> Source: [Deleteplaybackkeypair](src/AmazonInteractiveVideoService/Api/Deleteplaybackkeypair.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePlaybackKeyPair(DeletePlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified authorization key pair. This invalidates future viewer tokens generated using the key pair’s privateKey. For more information, see Setting Up Private Channels in the Amazon IVS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deleteplaybackkeypair.DeletePlaybackKeyPair(
        new DeletePlaybackKeyPairOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePlaybackKeyPairError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deleteplaybackkeypair.DeletePlaybackKeyPairAsResult(
    new DeletePlaybackKeyPairOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePlaybackKeyPairOperationRequest](src/AmazonInteractiveVideoService/Requests/Deleteplaybackkeypair/DeletePlaybackKeyPairOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeletePlaybackKeyPairError](src/AmazonInteractiveVideoService/Errors/DeletePlaybackKeyPairError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeletePlaybackKeyPairError&gt;&gt; DeletePlaybackKeyPairAsResult(DeletePlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deleterecordingconfiguration

> Source: [Deleterecordingconfiguration](src/AmazonInteractiveVideoService/Api/Deleterecordingconfiguration.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteRecordingConfiguration(DeleteRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the recording configuration for the specified ARN. If you try to delete a recording configuration that is associated with a channel, you will get an error (409 ConflictException). To avoid this, for all channels that reference the recording configuration, first use UpdateChannel to set the recordingConfigurationArn field to an empty string, then use DeleteRecordingConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deleterecordingconfiguration.DeleteRecordingConfiguration(
        new DeleteRecordingConfigurationOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRecordingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deleterecordingconfiguration.DeleteRecordingConfigurationAsResult(
    new DeleteRecordingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecordingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Deleterecordingconfiguration/DeleteRecordingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteRecordingConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteRecordingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteRecordingConfigurationError&gt;&gt; DeleteRecordingConfigurationAsResult(DeleteRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deletestreamkey

> Source: [Deletestreamkey](src/AmazonInteractiveVideoService/Api/Deletestreamkey.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteStreamKey(DeleteStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the stream key for the specified ARN, so it can no longer be used to stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deletestreamkey.DeleteStreamKey(new DeleteStreamKeyOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteStreamKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deletestreamkey.DeleteStreamKeyAsResult(new DeleteStreamKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStreamKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Deletestreamkey/DeleteStreamKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteStreamKeyError](src/AmazonInteractiveVideoService/Errors/DeleteStreamKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteStreamKeyError&gt;&gt; DeleteStreamKeyAsResult(DeleteStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getchannel

> Source: [Getchannel](src/AmazonInteractiveVideoService/Api/Getchannel.cs)

<details>
<summary><code>Task&lt;GetChannelResponse&gt; GetChannel(GetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the channel configuration for the specified channel ARN. See also BatchGetChannel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getchannel.GetChannel(new GetChannelOperationRequest());
    // TODO: Handle 'response' of type GetChannelResponse
}
catch (ApiException<GetChannelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Getchannel.GetChannelAsResult(new GetChannelOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetChannelOperationRequest](src/AmazonInteractiveVideoService/Requests/Getchannel/GetChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetChannelResponse](src/AmazonInteractiveVideoService/Models/GetChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetChannelError](src/AmazonInteractiveVideoService/Errors/GetChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetChannelResponse, GetChannelError&gt;&gt; GetChannelAsResult(GetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getplaybackkeypair

> Source: [Getplaybackkeypair](src/AmazonInteractiveVideoService/Api/Getplaybackkeypair.cs)

<details>
<summary><code>Task&lt;GetPlaybackKeyPairResponse&gt; GetPlaybackKeyPair(GetPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a specified playback authorization key pair and returns the arn and fingerprint. The privateKey held by the caller can be used to generate viewer authorization tokens, to grant viewers access to private channels. For more information, see Setting Up Private Channels in the Amazon IVS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getplaybackkeypair.GetPlaybackKeyPair(new GetPlaybackKeyPairOperationRequest());
    // TODO: Handle 'response' of type GetPlaybackKeyPairResponse
}
catch (ApiException<GetPlaybackKeyPairError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Getplaybackkeypair.GetPlaybackKeyPairAsResult(new GetPlaybackKeyPairOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetPlaybackKeyPairResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPlaybackKeyPairOperationRequest](src/AmazonInteractiveVideoService/Requests/Getplaybackkeypair/GetPlaybackKeyPairOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPlaybackKeyPairResponse](src/AmazonInteractiveVideoService/Models/GetPlaybackKeyPairResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetPlaybackKeyPairError](src/AmazonInteractiveVideoService/Errors/GetPlaybackKeyPairError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetPlaybackKeyPairResponse, GetPlaybackKeyPairError&gt;&gt; GetPlaybackKeyPairAsResult(GetPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getrecordingconfiguration

> Source: [Getrecordingconfiguration](src/AmazonInteractiveVideoService/Api/Getrecordingconfiguration.cs)

<details>
<summary><code>Task&lt;GetRecordingConfigurationResponse&gt; GetRecordingConfiguration(GetRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the recording configuration for the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getrecordingconfiguration.GetRecordingConfiguration(
        new GetRecordingConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetRecordingConfigurationResponse
}
catch (ApiException<GetRecordingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Getrecordingconfiguration.GetRecordingConfigurationAsResult(
    new GetRecordingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRecordingConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Getrecordingconfiguration/GetRecordingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRecordingConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetRecordingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetRecordingConfigurationError](src/AmazonInteractiveVideoService/Errors/GetRecordingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRecordingConfigurationResponse, GetRecordingConfigurationError&gt;&gt; GetRecordingConfigurationAsResult(GetRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getstream

> Source: [Getstream](src/AmazonInteractiveVideoService/Api/Getstream.cs)

<details>
<summary><code>Task&lt;GetStreamResponse&gt; GetStream(GetStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the active (live) stream on a specified channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getstream.GetStream(new GetStreamOperationRequest());
    // TODO: Handle 'response' of type GetStreamResponse
}
catch (ApiException<GetStreamError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Getstream.GetStreamAsResult(new GetStreamOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStreamResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamOperationRequest](src/AmazonInteractiveVideoService/Requests/Getstream/GetStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamResponse](src/AmazonInteractiveVideoService/Models/GetStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetStreamError](src/AmazonInteractiveVideoService/Errors/GetStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStreamResponse, GetStreamError&gt;&gt; GetStreamAsResult(GetStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getstreamkey

> Source: [Getstreamkey](src/AmazonInteractiveVideoService/Api/Getstreamkey.cs)

<details>
<summary><code>Task&lt;GetStreamKeyResponse&gt; GetStreamKey(GetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets stream-key information for a specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getstreamkey.GetStreamKey(new GetStreamKeyOperationRequest());
    // TODO: Handle 'response' of type GetStreamKeyResponse
}
catch (ApiException<GetStreamKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Getstreamkey.GetStreamKeyAsResult(new GetStreamKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStreamKeyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Getstreamkey/GetStreamKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamKeyResponse](src/AmazonInteractiveVideoService/Models/GetStreamKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetStreamKeyError](src/AmazonInteractiveVideoService/Errors/GetStreamKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStreamKeyResponse, GetStreamKeyError&gt;&gt; GetStreamKeyAsResult(GetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getstreamsession

> Source: [Getstreamsession](src/AmazonInteractiveVideoService/Api/Getstreamsession.cs)

<details>
<summary><code>Task&lt;GetStreamSessionResponse&gt; GetStreamSession(GetStreamSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets metadata on a specified stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getstreamsession.GetStreamSession(new GetStreamSessionOperationRequest());
    // TODO: Handle 'response' of type GetStreamSessionResponse
}
catch (ApiException<GetStreamSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Getstreamsession.GetStreamSessionAsResult(new GetStreamSessionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStreamSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamSessionOperationRequest](src/AmazonInteractiveVideoService/Requests/Getstreamsession/GetStreamSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamSessionResponse](src/AmazonInteractiveVideoService/Models/GetStreamSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetStreamSessionError](src/AmazonInteractiveVideoService/Errors/GetStreamSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStreamSessionResponse, GetStreamSessionError&gt;&gt; GetStreamSessionAsResult(GetStreamSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Importplaybackkeypair

> Source: [Importplaybackkeypair](src/AmazonInteractiveVideoService/Api/Importplaybackkeypair.cs)

<details>
<summary><code>Task&lt;ImportPlaybackKeyPairResponse&gt; ImportPlaybackKeyPair(ImportPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports the public portion of a new key pair and returns its arn and fingerprint. The privateKey can then be used to generate viewer authorization tokens, to grant viewers access to private channels. For more information, see Setting Up Private Channels in the Amazon IVS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Importplaybackkeypair.ImportPlaybackKeyPair(
        new ImportPlaybackKeyPairOperationRequest());
    // TODO: Handle 'response' of type ImportPlaybackKeyPairResponse
}
catch (ApiException<ImportPlaybackKeyPairError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Importplaybackkeypair.ImportPlaybackKeyPairAsResult(
    new ImportPlaybackKeyPairOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ImportPlaybackKeyPairResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportPlaybackKeyPairOperationRequest](src/AmazonInteractiveVideoService/Requests/Importplaybackkeypair/ImportPlaybackKeyPairOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImportPlaybackKeyPairResponse](src/AmazonInteractiveVideoService/Models/ImportPlaybackKeyPairResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ImportPlaybackKeyPairError](src/AmazonInteractiveVideoService/Errors/ImportPlaybackKeyPairError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ImportPlaybackKeyPairResponse, ImportPlaybackKeyPairError&gt;&gt; ImportPlaybackKeyPairAsResult(ImportPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Listchannels

> Source: [Listchannels](src/AmazonInteractiveVideoService/Api/Listchannels.cs)

<details>
<summary><code>Task&lt;ListChannelsResponse&gt; ListChannels(ListChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all channels in your account, in the Amazon Web Services region where the API request is processed. This list can be filtered to match a specified name or recording-configuration ARN. Filters are mutually exclusive and cannot be used together. If you try to use both filters, you will get an error (409 ConflictException).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listchannels.ListChannels(new ListChannelsOperationRequest());
    // TODO: Handle 'response' of type ListChannelsResponse
}
catch (ApiException<ListChannelsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Listchannels.ListChannelsAsResult(new ListChannelsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListChannelsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListChannelsOperationRequest](src/AmazonInteractiveVideoService/Requests/Listchannels/ListChannelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListChannelsResponse](src/AmazonInteractiveVideoService/Models/ListChannelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListChannelsError](src/AmazonInteractiveVideoService/Errors/ListChannelsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListChannelsResponse, ListChannelsError&gt;&gt; ListChannelsAsResult(ListChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Listplaybackkeypairs

> Source: [Listplaybackkeypairs](src/AmazonInteractiveVideoService/Api/Listplaybackkeypairs.cs)

<details>
<summary><code>Task&lt;ListPlaybackKeyPairsResponse&gt; ListPlaybackKeyPairs(ListPlaybackKeyPairsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about playback key pairs. For more information, see Setting Up Private Channels in the Amazon IVS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listplaybackkeypairs.ListPlaybackKeyPairs(new ListPlaybackKeyPairsOperationRequest());
    // TODO: Handle 'response' of type ListPlaybackKeyPairsResponse
}
catch (ApiException<ListPlaybackKeyPairsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Listplaybackkeypairs.ListPlaybackKeyPairsAsResult(new ListPlaybackKeyPairsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPlaybackKeyPairsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPlaybackKeyPairsOperationRequest](src/AmazonInteractiveVideoService/Requests/Listplaybackkeypairs/ListPlaybackKeyPairsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPlaybackKeyPairsResponse](src/AmazonInteractiveVideoService/Models/ListPlaybackKeyPairsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListPlaybackKeyPairsError](src/AmazonInteractiveVideoService/Errors/ListPlaybackKeyPairsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPlaybackKeyPairsResponse, ListPlaybackKeyPairsError&gt;&gt; ListPlaybackKeyPairsAsResult(ListPlaybackKeyPairsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Listrecordingconfigurations

> Source: [Listrecordingconfigurations](src/AmazonInteractiveVideoService/Api/Listrecordingconfigurations.cs)

<details>
<summary><code>Task&lt;ListRecordingConfigurationsResponse&gt; ListRecordingConfigurations(ListRecordingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all recording configurations in your account, in the Amazon Web Services region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listrecordingconfigurations.ListRecordingConfigurations(
        new ListRecordingConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListRecordingConfigurationsResponse
}
catch (ApiException<ListRecordingConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Listrecordingconfigurations.ListRecordingConfigurationsAsResult(
    new ListRecordingConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRecordingConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecordingConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Listrecordingconfigurations/ListRecordingConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRecordingConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListRecordingConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListRecordingConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListRecordingConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRecordingConfigurationsResponse, ListRecordingConfigurationsError&gt;&gt; ListRecordingConfigurationsAsResult(ListRecordingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Liststreamkeys

> Source: [Liststreamkeys](src/AmazonInteractiveVideoService/Api/Liststreamkeys.cs)

<details>
<summary><code>Task&lt;ListStreamKeysResponse&gt; ListStreamKeys(ListStreamKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about stream keys for the specified channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Liststreamkeys.ListStreamKeys(new ListStreamKeysOperationRequest());
    // TODO: Handle 'response' of type ListStreamKeysResponse
}
catch (ApiException<ListStreamKeysError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Liststreamkeys.ListStreamKeysAsResult(new ListStreamKeysOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStreamKeysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamKeysOperationRequest](src/AmazonInteractiveVideoService/Requests/Liststreamkeys/ListStreamKeysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamKeysResponse](src/AmazonInteractiveVideoService/Models/ListStreamKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListStreamKeysError](src/AmazonInteractiveVideoService/Errors/ListStreamKeysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStreamKeysResponse, ListStreamKeysError&gt;&gt; ListStreamKeysAsResult(ListStreamKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Liststreams

> Source: [Liststreams](src/AmazonInteractiveVideoService/Api/Liststreams.cs)

<details>
<summary><code>Task&lt;ListStreamsResponse&gt; ListStreams(ListStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about live streams in your account, in the Amazon Web Services region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Liststreams.ListStreams(new ListStreamsOperationRequest());
    // TODO: Handle 'response' of type ListStreamsResponse
}
catch (ApiException<ListStreamsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Liststreams.ListStreamsAsResult(new ListStreamsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStreamsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamsOperationRequest](src/AmazonInteractiveVideoService/Requests/Liststreams/ListStreamsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamsResponse](src/AmazonInteractiveVideoService/Models/ListStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListStreamsError](src/AmazonInteractiveVideoService/Errors/ListStreamsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStreamsResponse, ListStreamsError&gt;&gt; ListStreamsAsResult(ListStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Liststreamsessions

> Source: [Liststreamsessions](src/AmazonInteractiveVideoService/Api/Liststreamsessions.cs)

<details>
<summary><code>Task&lt;ListStreamSessionsResponse&gt; ListStreamSessions(ListStreamSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a summary of current and previous streams for a specified channel in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Liststreamsessions.ListStreamSessions(new ListStreamSessionsOperationRequest());
    // TODO: Handle 'response' of type ListStreamSessionsResponse
}
catch (ApiException<ListStreamSessionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Liststreamsessions.ListStreamSessionsAsResult(new ListStreamSessionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStreamSessionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamSessionsOperationRequest](src/AmazonInteractiveVideoService/Requests/Liststreamsessions/ListStreamSessionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamSessionsResponse](src/AmazonInteractiveVideoService/Models/ListStreamSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListStreamSessionsError](src/AmazonInteractiveVideoService/Errors/ListStreamSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStreamSessionsResponse, ListStreamSessionsError&gt;&gt; ListStreamSessionsAsResult(ListStreamSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonInteractiveVideoService/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreateAdConfigurationResponse&gt; CreateAdConfiguration(CreateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new ad configuration to be used for server-side ad insertion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateAdConfiguration(new CreateAdConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateAdConfigurationResponse
}
catch (ApiException<CreateAdConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateAdConfigurationAsResult(new CreateAdConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAdConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAdConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateAdConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAdConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateAdConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateAdConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateAdConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAdConfigurationResponse, CreateAdConfigurationError&gt;&gt; CreateAdConfigurationAsResult(CreateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateChatTokenResponse&gt; CreateChatToken(CreateChatTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an encrypted token that is used by a chat participant to establish an individual WebSocket chat connection to a room. When the token is used to connect to chat, the connection is valid for the session duration specified in the request. The token becomes invalid at the token-expiration timestamp included in the response. Use the capabilities field to permit an end user to send messages or moderate a room. The attributes field securely attaches structured data to the chat session; the data is included within each message sent by the end user and received by other participants in the room. Common use cases for attributes include passing end-user profile data like an icon, display name, colors, badges, and other display features. Encryption keys are owned by Amazon IVS Chat and never used directly by your application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateChatToken(new CreateChatTokenOperationRequest());
    // TODO: Handle 'response' of type CreateChatTokenResponse
}
catch (ApiException<CreateChatTokenError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateChatTokenAsResult(new CreateChatTokenOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateChatTokenResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateChatTokenOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateChatTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateChatTokenResponse](src/AmazonInteractiveVideoService/Models/CreateChatTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateChatTokenError](src/AmazonInteractiveVideoService/Errors/CreateChatTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateChatTokenResponse, CreateChatTokenError&gt;&gt; CreateChatTokenAsResult(CreateChatTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateEncoderConfigurationResponse&gt; CreateEncoderConfiguration(CreateEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an EncoderConfiguration object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateEncoderConfiguration(new CreateEncoderConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateEncoderConfigurationResponse
}
catch (ApiException<CreateEncoderConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateEncoderConfigurationAsResult(
    new CreateEncoderConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateEncoderConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEncoderConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateEncoderConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEncoderConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateEncoderConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateEncoderConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateEncoderConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateEncoderConfigurationResponse, CreateEncoderConfigurationError&gt;&gt; CreateEncoderConfigurationAsResult(CreateEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFailoverSlateConfigurationResponse&gt; CreateFailoverSlateConfiguration(CreateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new failover slate configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateFailoverSlateConfiguration(
        new CreateFailoverSlateConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateFailoverSlateConfigurationResponse
}
catch (ApiException<CreateFailoverSlateConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateFailoverSlateConfigurationAsResult(
    new CreateFailoverSlateConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFailoverSlateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFailoverSlateConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateFailoverSlateConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFailoverSlateConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateFailoverSlateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateFailoverSlateConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateFailoverSlateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFailoverSlateConfigurationResponse, CreateFailoverSlateConfigurationError&gt;&gt; CreateFailoverSlateConfigurationAsResult(CreateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateIngestConfigurationResponse&gt; CreateIngestConfiguration(CreateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new IngestConfiguration resource, used to specify the ingest protocol for a stage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateIngestConfiguration(new CreateIngestConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateIngestConfigurationResponse
}
catch (ApiException<CreateIngestConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateIngestConfigurationAsResult(new CreateIngestConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateIngestConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIngestConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateIngestConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIngestConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateIngestConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateIngestConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateIngestConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateIngestConfigurationResponse, CreateIngestConfigurationError&gt;&gt; CreateIngestConfigurationAsResult(CreateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateLoggingConfigurationResponse&gt; CreateLoggingConfiguration(CreateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a logging configuration that allows clients to store and record sent messages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateLoggingConfiguration(new CreateLoggingConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateLoggingConfigurationResponse
}
catch (ApiException<CreateLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateLoggingConfigurationAsResult(
    new CreateLoggingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLoggingConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLoggingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateLoggingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLoggingConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateLoggingConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateLoggingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLoggingConfigurationResponse, CreateLoggingConfigurationError&gt;&gt; CreateLoggingConfigurationAsResult(CreateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateParticipantTokenResponse&gt; CreateParticipantToken(CreateParticipantTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an additional token for a specified stage. This can be done after stage creation or when tokens expire. Tokens always are scoped to the stage for which they are created. Encryption keys are owned by Amazon IVS and never used directly by your application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateParticipantToken(new CreateParticipantTokenOperationRequest());
    // TODO: Handle 'response' of type CreateParticipantTokenResponse
}
catch (ApiException<CreateParticipantTokenError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateParticipantTokenAsResult(new CreateParticipantTokenOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateParticipantTokenResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateParticipantTokenOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateParticipantTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateParticipantTokenResponse](src/AmazonInteractiveVideoService/Models/CreateParticipantTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateParticipantTokenError](src/AmazonInteractiveVideoService/Errors/CreateParticipantTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateParticipantTokenResponse, CreateParticipantTokenError&gt;&gt; CreateParticipantTokenAsResult(CreateParticipantTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePlaybackRestrictionPolicyResponse&gt; CreatePlaybackRestrictionPolicy(CreatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new playback restriction policy, for constraining playback by countries and/or origins.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreatePlaybackRestrictionPolicy(
        new CreatePlaybackRestrictionPolicyOperationRequest());
    // TODO: Handle 'response' of type CreatePlaybackRestrictionPolicyResponse
}
catch (ApiException<CreatePlaybackRestrictionPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreatePlaybackRestrictionPolicyAsResult(
    new CreatePlaybackRestrictionPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatePlaybackRestrictionPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePlaybackRestrictionPolicyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreatePlaybackRestrictionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePlaybackRestrictionPolicyResponse](src/AmazonInteractiveVideoService/Models/CreatePlaybackRestrictionPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreatePlaybackRestrictionPolicyError](src/AmazonInteractiveVideoService/Errors/CreatePlaybackRestrictionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatePlaybackRestrictionPolicyResponse, CreatePlaybackRestrictionPolicyError&gt;&gt; CreatePlaybackRestrictionPolicyAsResult(CreatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRoomResponse&gt; CreateRoom(CreateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a room that allows clients to connect and pass messages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateRoom(new CreateRoomOperationRequest());
    // TODO: Handle 'response' of type CreateRoomResponse
}
catch (ApiException<CreateRoomError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateRoomAsResult(new CreateRoomOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRoomResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRoomOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateRoomOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRoomResponse](src/AmazonInteractiveVideoService/Models/CreateRoomResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateRoomError](src/AmazonInteractiveVideoService/Errors/CreateRoomError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRoomResponse, CreateRoomError&gt;&gt; CreateRoomAsResult(CreateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateStageResponse&gt; CreateStage(CreateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new stage (and optionally participant tokens).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateStage(new CreateStageOperationRequest());
    // TODO: Handle 'response' of type CreateStageResponse
}
catch (ApiException<CreateStageError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateStageAsResult(new CreateStageOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateStageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStageOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateStageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStageResponse](src/AmazonInteractiveVideoService/Models/CreateStageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateStageError](src/AmazonInteractiveVideoService/Errors/CreateStageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateStageResponse, CreateStageError&gt;&gt; CreateStageAsResult(CreateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateStorageConfigurationResponse&gt; CreateStorageConfiguration(CreateStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new storage configuration, used to enable recording to Amazon S3. When a StorageConfiguration is created, IVS will modify the S3 bucketPolicy of the provided bucket. This will ensure that IVS has sufficient permissions to write content to the provided bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateStorageConfiguration(new CreateStorageConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateStorageConfigurationResponse
}
catch (ApiException<CreateStorageConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateStorageConfigurationAsResult(
    new CreateStorageConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateStorageConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStorageConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/CreateStorageConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStorageConfigurationResponse](src/AmazonInteractiveVideoService/Models/CreateStorageConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[CreateStorageConfigurationError](src/AmazonInteractiveVideoService/Errors/CreateStorageConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateStorageConfigurationResponse, CreateStorageConfigurationError&gt;&gt; CreateStorageConfigurationAsResult(CreateStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteAdConfiguration(DeleteAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified ad configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteAdConfiguration(new DeleteAdConfigurationOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAdConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteAdConfigurationAsResult(new DeleteAdConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAdConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteAdConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteAdConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteAdConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteAdConfigurationError&gt;&gt; DeleteAdConfigurationAsResult(DeleteAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteEncoderConfiguration(DeleteEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an EncoderConfiguration resource. Ensures that no Compositions are using this template; otherwise, returns an error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteEncoderConfiguration(new DeleteEncoderConfigurationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteEncoderConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteEncoderConfigurationAsResult(
    new DeleteEncoderConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEncoderConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteEncoderConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteEncoderConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteEncoderConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteEncoderConfigurationError&gt;&gt; DeleteEncoderConfigurationAsResult(DeleteEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteFailoverSlateConfiguration(DeleteFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified failover slate configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteFailoverSlateConfiguration(
        new DeleteFailoverSlateConfigurationOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteFailoverSlateConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteFailoverSlateConfigurationAsResult(
    new DeleteFailoverSlateConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFailoverSlateConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteFailoverSlateConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteFailoverSlateConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteFailoverSlateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteFailoverSlateConfigurationError&gt;&gt; DeleteFailoverSlateConfigurationAsResult(DeleteFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIngestConfiguration(DeleteIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified IngestConfiguration, so it can no longer be used to broadcast. An IngestConfiguration cannot be deleted if the publisher is actively streaming to a stage, unless force is set to true.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteIngestConfiguration(new DeleteIngestConfigurationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIngestConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteIngestConfigurationAsResult(new DeleteIngestConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIngestConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteIngestConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteIngestConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteIngestConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteIngestConfigurationError&gt;&gt; DeleteIngestConfigurationAsResult(DeleteIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteLoggingConfiguration(DeleteLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified logging configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteLoggingConfiguration(new DeleteLoggingConfigurationOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteLoggingConfigurationAsResult(
    new DeleteLoggingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLoggingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteLoggingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteLoggingConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteLoggingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteLoggingConfigurationError&gt;&gt; DeleteLoggingConfigurationAsResult(DeleteLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMessageResponse&gt; DeleteMessage(DeleteMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends an event to a specific room which directs clients to delete a specific message; that is, unrender it from view and delete it from the client’s chat history. This event’s EventName is aws:DELETE_MESSAGE. This replicates the DeleteMessage WebSocket operation in the Amazon IVS Chat Messaging API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteMessage(new DeleteMessageOperationRequest());
    // TODO: Handle 'response' of type DeleteMessageResponse
}
catch (ApiException<DeleteMessageError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteMessageAsResult(new DeleteMessageOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteMessageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMessageOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteMessageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMessageResponse](src/AmazonInteractiveVideoService/Models/DeleteMessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteMessageError](src/AmazonInteractiveVideoService/Errors/DeleteMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteMessageResponse, DeleteMessageError&gt;&gt; DeleteMessageAsResult(DeleteMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeletePlaybackRestrictionPolicy(DeletePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified playback restriction policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeletePlaybackRestrictionPolicy(
        new DeletePlaybackRestrictionPolicyOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeletePlaybackRestrictionPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeletePlaybackRestrictionPolicyAsResult(
    new DeletePlaybackRestrictionPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePlaybackRestrictionPolicyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeletePlaybackRestrictionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeletePlaybackRestrictionPolicyError](src/AmazonInteractiveVideoService/Errors/DeletePlaybackRestrictionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeletePlaybackRestrictionPolicyError&gt;&gt; DeletePlaybackRestrictionPolicyAsResult(DeletePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePublicKey(DeletePublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified public key used to sign stage participant tokens. This invalidates future participant tokens generated using the key pair’s private key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeletePublicKey(new DeletePublicKeyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePublicKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeletePublicKeyAsResult(new DeletePublicKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePublicKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeletePublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeletePublicKeyError](src/AmazonInteractiveVideoService/Errors/DeletePublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeletePublicKeyError&gt;&gt; DeletePublicKeyAsResult(DeletePublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteRoom(DeleteRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified room.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteRoom(new DeleteRoomOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRoomError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteRoomAsResult(new DeleteRoomOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRoomOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteRoomOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteRoomError](src/AmazonInteractiveVideoService/Errors/DeleteRoomError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteRoomError&gt;&gt; DeleteRoomAsResult(DeleteRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteStage(DeleteStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shuts down and deletes the specified stage (disconnecting all participants). This operation also removes the stageArn from the associated IngestConfiguration, if there are participants using the IngestConfiguration to publish to the stage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteStage(new DeleteStageOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteStageError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteStageAsResult(new DeleteStageOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStageOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteStageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteStageError](src/AmazonInteractiveVideoService/Errors/DeleteStageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteStageError&gt;&gt; DeleteStageAsResult(DeleteStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteStorageConfiguration(DeleteStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the storage configuration for the specified ARN. If you try to delete a storage configuration that is used by a Composition, you will get an error (409 ConflictException). To avoid this, for all Compositions that reference the storage configuration, first use StopComposition and wait for it to complete, then use DeleteStorageConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteStorageConfiguration(new DeleteStorageConfigurationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteStorageConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteStorageConfigurationAsResult(
    new DeleteStorageConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStorageConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DeleteStorageConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DeleteStorageConfigurationError](src/AmazonInteractiveVideoService/Errors/DeleteStorageConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteStorageConfigurationError&gt;&gt; DeleteStorageConfigurationAsResult(DeleteStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisconnectParticipant(DisconnectParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disconnects a specified participant from a specified stage. If the participant is publishing using an IngestConfiguration, DisconnectParticipant also updates the stageArn in the IngestConfiguration to be an empty string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisconnectParticipant(new DisconnectParticipantOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisconnectParticipantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisconnectParticipantAsResult(new DisconnectParticipantOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisconnectParticipantOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DisconnectParticipantOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DisconnectParticipantError](src/AmazonInteractiveVideoService/Errors/DisconnectParticipantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisconnectParticipantError&gt;&gt; DisconnectParticipantAsResult(DisconnectParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisconnectUser(DisconnectUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disconnects all connections using a specified user ID from a room. This replicates the DisconnectUser WebSocket operation in the Amazon IVS Chat Messaging API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisconnectUser(new DisconnectUserOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisconnectUserError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisconnectUserAsResult(new DisconnectUserOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisconnectUserOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/DisconnectUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[DisconnectUserError](src/AmazonInteractiveVideoService/Errors/DisconnectUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisconnectUserError&gt;&gt; DisconnectUserAsResult(DisconnectUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAdConfigurationResponse&gt; GetAdConfiguration(GetAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the ad configuration represented by the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAdConfiguration(new GetAdConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetAdConfigurationResponse
}
catch (ApiException<GetAdConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAdConfigurationAsResult(new GetAdConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAdConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetAdConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAdConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetAdConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetAdConfigurationError](src/AmazonInteractiveVideoService/Errors/GetAdConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAdConfigurationResponse, GetAdConfigurationError&gt;&gt; GetAdConfigurationAsResult(GetAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCompositionResponse&gt; GetComposition(GetCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get information about the specified Composition resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetComposition(new GetCompositionOperationRequest());
    // TODO: Handle 'response' of type GetCompositionResponse
}
catch (ApiException<GetCompositionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCompositionAsResult(new GetCompositionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCompositionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCompositionOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetCompositionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCompositionResponse](src/AmazonInteractiveVideoService/Models/GetCompositionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetCompositionError](src/AmazonInteractiveVideoService/Errors/GetCompositionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCompositionResponse, GetCompositionError&gt;&gt; GetCompositionAsResult(GetCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEncoderConfigurationResponse&gt; GetEncoderConfiguration(GetEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified EncoderConfiguration resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEncoderConfiguration(new GetEncoderConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetEncoderConfigurationResponse
}
catch (ApiException<GetEncoderConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetEncoderConfigurationAsResult(new GetEncoderConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEncoderConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEncoderConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetEncoderConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEncoderConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetEncoderConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetEncoderConfigurationError](src/AmazonInteractiveVideoService/Errors/GetEncoderConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEncoderConfigurationResponse, GetEncoderConfigurationError&gt;&gt; GetEncoderConfigurationAsResult(GetEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFailoverSlateConfigurationResponse&gt; GetFailoverSlateConfiguration(GetFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the failover slate configuration for the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetFailoverSlateConfiguration(
        new GetFailoverSlateConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetFailoverSlateConfigurationResponse
}
catch (ApiException<GetFailoverSlateConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetFailoverSlateConfigurationAsResult(
    new GetFailoverSlateConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFailoverSlateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFailoverSlateConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetFailoverSlateConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFailoverSlateConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetFailoverSlateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetFailoverSlateConfigurationError](src/AmazonInteractiveVideoService/Errors/GetFailoverSlateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFailoverSlateConfigurationResponse, GetFailoverSlateConfigurationError&gt;&gt; GetFailoverSlateConfigurationAsResult(GetFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIngestConfigurationResponse&gt; GetIngestConfiguration(GetIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified IngestConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetIngestConfiguration(new GetIngestConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetIngestConfigurationResponse
}
catch (ApiException<GetIngestConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetIngestConfigurationAsResult(new GetIngestConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIngestConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIngestConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetIngestConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIngestConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetIngestConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetIngestConfigurationError](src/AmazonInteractiveVideoService/Errors/GetIngestConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIngestConfigurationResponse, GetIngestConfigurationError&gt;&gt; GetIngestConfigurationAsResult(GetIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLoggingConfigurationResponse&gt; GetLoggingConfiguration(GetLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the specified logging configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetLoggingConfiguration(new GetLoggingConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetLoggingConfigurationResponse
}
catch (ApiException<GetLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLoggingConfigurationAsResult(new GetLoggingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLoggingConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLoggingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetLoggingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLoggingConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetLoggingConfigurationError](src/AmazonInteractiveVideoService/Errors/GetLoggingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLoggingConfigurationResponse, GetLoggingConfigurationError&gt;&gt; GetLoggingConfigurationAsResult(GetLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetParticipantResponse&gt; GetParticipant(GetParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified participant token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetParticipant(new GetParticipantOperationRequest());
    // TODO: Handle 'response' of type GetParticipantResponse
}
catch (ApiException<GetParticipantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetParticipantAsResult(new GetParticipantOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetParticipantResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetParticipantOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetParticipantOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetParticipantResponse](src/AmazonInteractiveVideoService/Models/GetParticipantResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetParticipantError](src/AmazonInteractiveVideoService/Errors/GetParticipantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetParticipantResponse, GetParticipantError&gt;&gt; GetParticipantAsResult(GetParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPlaybackRestrictionPolicyResponse&gt; GetPlaybackRestrictionPolicy(GetPlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the specified playback restriction policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPlaybackRestrictionPolicy(
        new GetPlaybackRestrictionPolicyOperationRequest());
    // TODO: Handle 'response' of type GetPlaybackRestrictionPolicyResponse
}
catch (ApiException<GetPlaybackRestrictionPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPlaybackRestrictionPolicyAsResult(
    new GetPlaybackRestrictionPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetPlaybackRestrictionPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPlaybackRestrictionPolicyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetPlaybackRestrictionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPlaybackRestrictionPolicyResponse](src/AmazonInteractiveVideoService/Models/GetPlaybackRestrictionPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetPlaybackRestrictionPolicyError](src/AmazonInteractiveVideoService/Errors/GetPlaybackRestrictionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetPlaybackRestrictionPolicyResponse, GetPlaybackRestrictionPolicyError&gt;&gt; GetPlaybackRestrictionPolicyAsResult(GetPlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPublicKeyResponse&gt; GetPublicKey(GetPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information for the specified public key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPublicKey(new GetPublicKeyOperationRequest());
    // TODO: Handle 'response' of type GetPublicKeyResponse
}
catch (ApiException<GetPublicKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPublicKeyAsResult(new GetPublicKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetPublicKeyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPublicKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetPublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPublicKeyResponse](src/AmazonInteractiveVideoService/Models/GetPublicKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetPublicKeyError](src/AmazonInteractiveVideoService/Errors/GetPublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetPublicKeyResponse, GetPublicKeyError&gt;&gt; GetPublicKeyAsResult(GetPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRoomResponse&gt; GetRoom(GetRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the specified room.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRoom(new GetRoomOperationRequest());
    // TODO: Handle 'response' of type GetRoomResponse
}
catch (ApiException<GetRoomError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetRoomAsResult(new GetRoomOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRoomResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoomOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetRoomOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRoomResponse](src/AmazonInteractiveVideoService/Models/GetRoomResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetRoomError](src/AmazonInteractiveVideoService/Errors/GetRoomError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRoomResponse, GetRoomError&gt;&gt; GetRoomAsResult(GetRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStageResponse&gt; GetStage(GetStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information for the specified stage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetStage(new GetStageOperationRequest());
    // TODO: Handle 'response' of type GetStageResponse
}
catch (ApiException<GetStageError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetStageAsResult(new GetStageOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStageOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetStageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStageResponse](src/AmazonInteractiveVideoService/Models/GetStageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetStageError](src/AmazonInteractiveVideoService/Errors/GetStageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStageResponse, GetStageError&gt;&gt; GetStageAsResult(GetStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStageSessionResponse&gt; GetStageSession(GetStageSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information for the specified stage session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetStageSession(new GetStageSessionOperationRequest());
    // TODO: Handle 'response' of type GetStageSessionResponse
}
catch (ApiException<GetStageSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetStageSessionAsResult(new GetStageSessionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStageSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStageSessionOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetStageSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStageSessionResponse](src/AmazonInteractiveVideoService/Models/GetStageSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetStageSessionError](src/AmazonInteractiveVideoService/Errors/GetStageSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStageSessionResponse, GetStageSessionError&gt;&gt; GetStageSessionAsResult(GetStageSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStorageConfigurationResponse&gt; GetStorageConfiguration(GetStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the storage configuration for the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetStorageConfiguration(new GetStorageConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetStorageConfigurationResponse
}
catch (ApiException<GetStorageConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetStorageConfigurationAsResult(new GetStorageConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStorageConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStorageConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/GetStorageConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStorageConfigurationResponse](src/AmazonInteractiveVideoService/Models/GetStorageConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[GetStorageConfigurationError](src/AmazonInteractiveVideoService/Errors/GetStorageConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStorageConfigurationResponse, GetStorageConfigurationError&gt;&gt; GetStorageConfigurationAsResult(GetStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImportPublicKeyResponse&gt; ImportPublicKey(ImportPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Import a public key to be used for signing stage participant tokens.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ImportPublicKey(new ImportPublicKeyOperationRequest());
    // TODO: Handle 'response' of type ImportPublicKeyResponse
}
catch (ApiException<ImportPublicKeyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ImportPublicKeyAsResult(new ImportPublicKeyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ImportPublicKeyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportPublicKeyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ImportPublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImportPublicKeyResponse](src/AmazonInteractiveVideoService/Models/ImportPublicKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ImportPublicKeyError](src/AmazonInteractiveVideoService/Errors/ImportPublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ImportPublicKeyResponse, ImportPublicKeyError&gt;&gt; ImportPublicKeyAsResult(ImportPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InsertAdBreakResponse&gt; InsertAdBreak(InsertAdBreakOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Inserts an ad marker in the playlist for the specified channel and duration using the ad configuration associated with the channel. Note: AWS Elemental MediaTailor (EMT), the service that handles ad requests, provides CloudWatch metrics to help you monitor the success or failure of each InsertAdBreak operation. See Monitoring AWS Elemental MediaTailor with Amazon CloudWatch metrics in the AWS Elemental MediaTailor User Guide for details on available metrics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InsertAdBreak(new InsertAdBreakOperationRequest());
    // TODO: Handle 'response' of type InsertAdBreakResponse
}
catch (ApiException<InsertAdBreakError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.InsertAdBreakAsResult(new InsertAdBreakOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InsertAdBreakResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InsertAdBreakOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/InsertAdBreakOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InsertAdBreakResponse](src/AmazonInteractiveVideoService/Models/InsertAdBreakResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[InsertAdBreakError](src/AmazonInteractiveVideoService/Errors/InsertAdBreakError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InsertAdBreakResponse, InsertAdBreakError&gt;&gt; InsertAdBreakAsResult(InsertAdBreakOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAdConfigurationsResponse&gt; ListAdConfigurations(ListAdConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all ad configurations in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAdConfigurations(new ListAdConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListAdConfigurationsResponse
}
catch (ApiException<ListAdConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAdConfigurationsAsResult(new ListAdConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAdConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAdConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListAdConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAdConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListAdConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListAdConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListAdConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAdConfigurationsResponse, ListAdConfigurationsError&gt;&gt; ListAdConfigurationsAsResult(ListAdConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCompositionsResponse&gt; ListCompositions(ListCompositionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all Compositions in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCompositions(new ListCompositionsOperationRequest());
    // TODO: Handle 'response' of type ListCompositionsResponse
}
catch (ApiException<ListCompositionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListCompositionsAsResult(new ListCompositionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCompositionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCompositionsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListCompositionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCompositionsResponse](src/AmazonInteractiveVideoService/Models/ListCompositionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListCompositionsError](src/AmazonInteractiveVideoService/Errors/ListCompositionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCompositionsResponse, ListCompositionsError&gt;&gt; ListCompositionsAsResult(ListCompositionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEncoderConfigurationsResponse&gt; ListEncoderConfigurations(ListEncoderConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all EncoderConfigurations in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListEncoderConfigurations(new ListEncoderConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListEncoderConfigurationsResponse
}
catch (ApiException<ListEncoderConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListEncoderConfigurationsAsResult(new ListEncoderConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEncoderConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEncoderConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListEncoderConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEncoderConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListEncoderConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListEncoderConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListEncoderConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEncoderConfigurationsResponse, ListEncoderConfigurationsError&gt;&gt; ListEncoderConfigurationsAsResult(ListEncoderConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFailoverSlateConfigurationsResponse&gt; ListFailoverSlateConfigurations(ListFailoverSlateConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all failover slate configurations in your account, in the Amazon Web Services region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListFailoverSlateConfigurations(
        new ListFailoverSlateConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListFailoverSlateConfigurationsResponse
}
catch (ApiException<ListFailoverSlateConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListFailoverSlateConfigurationsAsResult(
    new ListFailoverSlateConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFailoverSlateConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFailoverSlateConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListFailoverSlateConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFailoverSlateConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListFailoverSlateConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListFailoverSlateConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListFailoverSlateConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFailoverSlateConfigurationsResponse, ListFailoverSlateConfigurationsError&gt;&gt; ListFailoverSlateConfigurationsAsResult(ListFailoverSlateConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIngestConfigurationsResponse&gt; ListIngestConfigurations(ListIngestConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all IngestConfigurations in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListIngestConfigurations(new ListIngestConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListIngestConfigurationsResponse
}
catch (ApiException<ListIngestConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListIngestConfigurationsAsResult(new ListIngestConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIngestConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIngestConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListIngestConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIngestConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListIngestConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListIngestConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListIngestConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIngestConfigurationsResponse, ListIngestConfigurationsError&gt;&gt; ListIngestConfigurationsAsResult(ListIngestConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLoggingConfigurationsResponse&gt; ListLoggingConfigurations(ListLoggingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all your logging configurations in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListLoggingConfigurations(new ListLoggingConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListLoggingConfigurationsResponse
}
catch (ApiException<ListLoggingConfigurationsError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListLoggingConfigurationsAsResult(new ListLoggingConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLoggingConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLoggingConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListLoggingConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLoggingConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListLoggingConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListLoggingConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListLoggingConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLoggingConfigurationsResponse, ListLoggingConfigurationsError&gt;&gt; ListLoggingConfigurationsAsResult(ListLoggingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListParticipantEventsResponse&gt; ListParticipantEvents(ListParticipantEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists events for a specified participant that occurred during a specified stage session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListParticipantEvents(new ListParticipantEventsOperationRequest());
    // TODO: Handle 'response' of type ListParticipantEventsResponse
}
catch (ApiException<ListParticipantEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListParticipantEventsAsResult(new ListParticipantEventsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListParticipantEventsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListParticipantEventsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListParticipantEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListParticipantEventsResponse](src/AmazonInteractiveVideoService/Models/ListParticipantEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListParticipantEventsError](src/AmazonInteractiveVideoService/Errors/ListParticipantEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListParticipantEventsResponse, ListParticipantEventsError&gt;&gt; ListParticipantEventsAsResult(ListParticipantEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListParticipantReplicasResponse&gt; ListParticipantReplicas(ListParticipantReplicasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the replicas for a participant from a source stage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListParticipantReplicas(new ListParticipantReplicasOperationRequest());
    // TODO: Handle 'response' of type ListParticipantReplicasResponse
}
catch (ApiException<ListParticipantReplicasError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListParticipantReplicasAsResult(new ListParticipantReplicasOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListParticipantReplicasResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListParticipantReplicasOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListParticipantReplicasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListParticipantReplicasResponse](src/AmazonInteractiveVideoService/Models/ListParticipantReplicasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListParticipantReplicasError](src/AmazonInteractiveVideoService/Errors/ListParticipantReplicasError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListParticipantReplicasResponse, ListParticipantReplicasError&gt;&gt; ListParticipantReplicasAsResult(ListParticipantReplicasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListParticipantsResponse&gt; ListParticipants(ListParticipantsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all participants in a specified stage session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListParticipants(new ListParticipantsOperationRequest());
    // TODO: Handle 'response' of type ListParticipantsResponse
}
catch (ApiException<ListParticipantsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListParticipantsAsResult(new ListParticipantsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListParticipantsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListParticipantsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListParticipantsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListParticipantsResponse](src/AmazonInteractiveVideoService/Models/ListParticipantsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListParticipantsError](src/AmazonInteractiveVideoService/Errors/ListParticipantsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListParticipantsResponse, ListParticipantsError&gt;&gt; ListParticipantsAsResult(ListParticipantsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPlaybackRestrictionPoliciesResponse&gt; ListPlaybackRestrictionPolicies(ListPlaybackRestrictionPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about playback restriction policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPlaybackRestrictionPolicies(
        new ListPlaybackRestrictionPoliciesOperationRequest());
    // TODO: Handle 'response' of type ListPlaybackRestrictionPoliciesResponse
}
catch (ApiException<ListPlaybackRestrictionPoliciesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListPlaybackRestrictionPoliciesAsResult(
    new ListPlaybackRestrictionPoliciesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPlaybackRestrictionPoliciesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPlaybackRestrictionPoliciesOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListPlaybackRestrictionPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPlaybackRestrictionPoliciesResponse](src/AmazonInteractiveVideoService/Models/ListPlaybackRestrictionPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListPlaybackRestrictionPoliciesError](src/AmazonInteractiveVideoService/Errors/ListPlaybackRestrictionPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPlaybackRestrictionPoliciesResponse, ListPlaybackRestrictionPoliciesError&gt;&gt; ListPlaybackRestrictionPoliciesAsResult(ListPlaybackRestrictionPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPublicKeysResponse&gt; ListPublicKeys(ListPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all public keys in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPublicKeys(new ListPublicKeysOperationRequest());
    // TODO: Handle 'response' of type ListPublicKeysResponse
}
catch (ApiException<ListPublicKeysError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListPublicKeysAsResult(new ListPublicKeysOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPublicKeysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPublicKeysOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListPublicKeysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPublicKeysResponse](src/AmazonInteractiveVideoService/Models/ListPublicKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListPublicKeysError](src/AmazonInteractiveVideoService/Errors/ListPublicKeysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPublicKeysResponse, ListPublicKeysError&gt;&gt; ListPublicKeysAsResult(ListPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRoomsResponse&gt; ListRooms(ListRoomsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all your rooms in the AWS region where the API request is processed. Results are sorted in descending order of updateTime.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRooms(new ListRoomsOperationRequest());
    // TODO: Handle 'response' of type ListRoomsResponse
}
catch (ApiException<ListRoomsError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListRoomsAsResult(new ListRoomsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRoomsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRoomsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListRoomsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRoomsResponse](src/AmazonInteractiveVideoService/Models/ListRoomsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListRoomsError](src/AmazonInteractiveVideoService/Errors/ListRoomsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRoomsResponse, ListRoomsError&gt;&gt; ListRoomsAsResult(ListRoomsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStageSessionsResponse&gt; ListStageSessions(ListStageSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all sessions for a specified stage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListStageSessions(new ListStageSessionsOperationRequest());
    // TODO: Handle 'response' of type ListStageSessionsResponse
}
catch (ApiException<ListStageSessionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListStageSessionsAsResult(new ListStageSessionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStageSessionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStageSessionsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListStageSessionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStageSessionsResponse](src/AmazonInteractiveVideoService/Models/ListStageSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListStageSessionsError](src/AmazonInteractiveVideoService/Errors/ListStageSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStageSessionsResponse, ListStageSessionsError&gt;&gt; ListStageSessionsAsResult(ListStageSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStagesResponse&gt; ListStages(ListStagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all stages in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListStages(new ListStagesOperationRequest());
    // TODO: Handle 'response' of type ListStagesResponse
}
catch (ApiException<ListStagesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListStagesAsResult(new ListStagesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStagesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStagesOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListStagesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStagesResponse](src/AmazonInteractiveVideoService/Models/ListStagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListStagesError](src/AmazonInteractiveVideoService/Errors/ListStagesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStagesResponse, ListStagesError&gt;&gt; ListStagesAsResult(ListStagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStorageConfigurationsResponse&gt; ListStorageConfigurations(ListStorageConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all storage configurations in your account, in the AWS region where the API request is processed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListStorageConfigurations(new ListStorageConfigurationsOperationRequest());
    // TODO: Handle 'response' of type ListStorageConfigurationsResponse
}
catch (ApiException<ListStorageConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListStorageConfigurationsAsResult(new ListStorageConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStorageConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStorageConfigurationsOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/ListStorageConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStorageConfigurationsResponse](src/AmazonInteractiveVideoService/Models/ListStorageConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListStorageConfigurationsError](src/AmazonInteractiveVideoService/Errors/ListStorageConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStorageConfigurationsResponse, ListStorageConfigurationsError&gt;&gt; ListStorageConfigurationsAsResult(ListStorageConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RevokeConnectionToken(RevokeConnectionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes the specified connection token so that it can no longer connect to a stage. This operation disconnects any participant currently connected with the revoked token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RevokeConnectionToken(new RevokeConnectionTokenOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RevokeConnectionTokenError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RevokeConnectionTokenAsResult(new RevokeConnectionTokenOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeConnectionTokenOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/RevokeConnectionTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[RevokeConnectionTokenError](src/AmazonInteractiveVideoService/Errors/RevokeConnectionTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, RevokeConnectionTokenError&gt;&gt; RevokeConnectionTokenAsResult(RevokeConnectionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SendEventResponse&gt; SendEvent(SendEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends an event to a room. Use this within your application’s business logic to send events to clients of a room; e.g., to notify clients to change the way the chat UI is rendered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SendEvent(new SendEventOperationRequest());
    // TODO: Handle 'response' of type SendEventResponse
}
catch (ApiException<SendEventError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SendEventAsResult(new SendEventOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SendEventResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendEventOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/SendEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SendEventResponse](src/AmazonInteractiveVideoService/Models/SendEventResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[SendEventError](src/AmazonInteractiveVideoService/Errors/SendEventError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SendEventResponse, SendEventError&gt;&gt; SendEventAsResult(SendEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartCompositionResponse&gt; StartComposition(StartCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a Composition from a stage based on the configuration provided in the request. A Composition is an ephemeral resource that exists after this operation returns successfully. Composition stops and the resource is deleted: When StopComposition is called. After a 1-minute timeout, when all participants are disconnected from the stage. After a 1-minute timeout, if there are no participants in the stage when StartComposition is called. When broadcasting to the IVS channel fails and all retries are exhausted. When broadcasting is disconnected and all attempts to reconnect are exhausted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartComposition(new StartCompositionOperationRequest());
    // TODO: Handle 'response' of type StartCompositionResponse
}
catch (ApiException<StartCompositionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartCompositionAsResult(new StartCompositionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartCompositionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCompositionOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/StartCompositionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartCompositionResponse](src/AmazonInteractiveVideoService/Models/StartCompositionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[StartCompositionError](src/AmazonInteractiveVideoService/Errors/StartCompositionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartCompositionResponse, StartCompositionError&gt;&gt; StartCompositionAsResult(StartCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartParticipantReplicationResponse&gt; StartParticipantReplication(StartParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts replicating a publishing participant from a source stage to a destination stage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartParticipantReplication(
        new StartParticipantReplicationOperationRequest());
    // TODO: Handle 'response' of type StartParticipantReplicationResponse
}
catch (ApiException<StartParticipantReplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartParticipantReplicationAsResult(
    new StartParticipantReplicationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartParticipantReplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartParticipantReplicationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/StartParticipantReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartParticipantReplicationResponse](src/AmazonInteractiveVideoService/Models/StartParticipantReplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[StartParticipantReplicationError](src/AmazonInteractiveVideoService/Errors/StartParticipantReplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartParticipantReplicationResponse, StartParticipantReplicationError&gt;&gt; StartParticipantReplicationAsResult(StartParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopComposition(StopCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops and deletes a Composition resource. Any broadcast from the Composition resource is stopped.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopComposition(new StopCompositionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopCompositionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopCompositionAsResult(new StopCompositionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopCompositionOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/StopCompositionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[StopCompositionError](src/AmazonInteractiveVideoService/Errors/StopCompositionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopCompositionError&gt;&gt; StopCompositionAsResult(StopCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopParticipantReplicationResponse&gt; StopParticipantReplication(StopParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a replicated participant session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopParticipantReplication(new StopParticipantReplicationOperationRequest());
    // TODO: Handle 'response' of type StopParticipantReplicationResponse
}
catch (ApiException<StopParticipantReplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopParticipantReplicationAsResult(
    new StopParticipantReplicationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopParticipantReplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopParticipantReplicationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/StopParticipantReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopParticipantReplicationResponse](src/AmazonInteractiveVideoService/Models/StopParticipantReplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[StopParticipantReplicationError](src/AmazonInteractiveVideoService/Errors/StopParticipantReplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopParticipantReplicationResponse, StopParticipantReplicationError&gt;&gt; StopParticipantReplicationAsResult(StopParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAdConfigurationResponse&gt; UpdateAdConfiguration(UpdateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified ad configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateAdConfiguration(new UpdateAdConfigurationOperationRequest());
    // TODO: Handle 'response' of type UpdateAdConfigurationResponse
}
catch (ApiException<UpdateAdConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateAdConfigurationAsResult(new UpdateAdConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAdConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAdConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdateAdConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAdConfigurationResponse](src/AmazonInteractiveVideoService/Models/UpdateAdConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateAdConfigurationError](src/AmazonInteractiveVideoService/Errors/UpdateAdConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAdConfigurationResponse, UpdateAdConfigurationError&gt;&gt; UpdateAdConfigurationAsResult(UpdateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFailoverSlateConfigurationResponse&gt; UpdateFailoverSlateConfiguration(UpdateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified failover slate configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateFailoverSlateConfiguration(
        new UpdateFailoverSlateConfigurationOperationRequest());
    // TODO: Handle 'response' of type UpdateFailoverSlateConfigurationResponse
}
catch (ApiException<UpdateFailoverSlateConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateFailoverSlateConfigurationAsResult(
    new UpdateFailoverSlateConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFailoverSlateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFailoverSlateConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdateFailoverSlateConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFailoverSlateConfigurationResponse](src/AmazonInteractiveVideoService/Models/UpdateFailoverSlateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateFailoverSlateConfigurationError](src/AmazonInteractiveVideoService/Errors/UpdateFailoverSlateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFailoverSlateConfigurationResponse, UpdateFailoverSlateConfigurationError&gt;&gt; UpdateFailoverSlateConfigurationAsResult(UpdateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIngestConfigurationResponse&gt; UpdateIngestConfiguration(UpdateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified IngestConfiguration. Only the stage ARN attached to the IngestConfiguration can be updated. An IngestConfiguration that is active cannot be updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateIngestConfiguration(new UpdateIngestConfigurationOperationRequest());
    // TODO: Handle 'response' of type UpdateIngestConfigurationResponse
}
catch (ApiException<UpdateIngestConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateIngestConfigurationAsResult(new UpdateIngestConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateIngestConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIngestConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdateIngestConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIngestConfigurationResponse](src/AmazonInteractiveVideoService/Models/UpdateIngestConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateIngestConfigurationError](src/AmazonInteractiveVideoService/Errors/UpdateIngestConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateIngestConfigurationResponse, UpdateIngestConfigurationError&gt;&gt; UpdateIngestConfigurationAsResult(UpdateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateLoggingConfigurationResponse&gt; UpdateLoggingConfiguration(UpdateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified logging configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateLoggingConfiguration(new UpdateLoggingConfigurationOperationRequest());
    // TODO: Handle 'response' of type UpdateLoggingConfigurationResponse
}
catch (ApiException<UpdateLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateLoggingConfigurationAsResult(
    new UpdateLoggingConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateLoggingConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLoggingConfigurationOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdateLoggingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateLoggingConfigurationResponse](src/AmazonInteractiveVideoService/Models/UpdateLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateLoggingConfigurationError](src/AmazonInteractiveVideoService/Errors/UpdateLoggingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateLoggingConfigurationResponse, UpdateLoggingConfigurationError&gt;&gt; UpdateLoggingConfigurationAsResult(UpdateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePlaybackRestrictionPolicyResponse&gt; UpdatePlaybackRestrictionPolicy(UpdatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified playback restriction policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdatePlaybackRestrictionPolicy(
        new UpdatePlaybackRestrictionPolicyOperationRequest());
    // TODO: Handle 'response' of type UpdatePlaybackRestrictionPolicyResponse
}
catch (ApiException<UpdatePlaybackRestrictionPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdatePlaybackRestrictionPolicyAsResult(
    new UpdatePlaybackRestrictionPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdatePlaybackRestrictionPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePlaybackRestrictionPolicyOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdatePlaybackRestrictionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePlaybackRestrictionPolicyResponse](src/AmazonInteractiveVideoService/Models/UpdatePlaybackRestrictionPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdatePlaybackRestrictionPolicyError](src/AmazonInteractiveVideoService/Errors/UpdatePlaybackRestrictionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdatePlaybackRestrictionPolicyResponse, UpdatePlaybackRestrictionPolicyError&gt;&gt; UpdatePlaybackRestrictionPolicyAsResult(UpdatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRoomResponse&gt; UpdateRoom(UpdateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a room’s configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateRoom(new UpdateRoomOperationRequest());
    // TODO: Handle 'response' of type UpdateRoomResponse
}
catch (ApiException<UpdateRoomError> ex)
{
    if (ex.Error.TryGetIvschatValidationException(out var error))
    {
        // TODO: Handle 'error' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRoomAsResult(new UpdateRoomOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRoomResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetIvschatValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type IvschatValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRoomOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdateRoomOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRoomResponse](src/AmazonInteractiveVideoService/Models/UpdateRoomResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateRoomError](src/AmazonInteractiveVideoService/Errors/UpdateRoomError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRoomResponse, UpdateRoomError&gt;&gt; UpdateRoomAsResult(UpdateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStageResponse&gt; UpdateStage(UpdateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a stage’s configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateStage(new UpdateStageOperationRequest());
    // TODO: Handle 'response' of type UpdateStageResponse
}
catch (ApiException<UpdateStageError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateStageAsResult(new UpdateStageOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateStageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStageOperationRequest](src/AmazonInteractiveVideoService/Requests/Operations/UpdateStageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStageResponse](src/AmazonInteractiveVideoService/Models/UpdateStageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateStageError](src/AmazonInteractiveVideoService/Errors/UpdateStageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateStageResponse, UpdateStageError&gt;&gt; UpdateStageAsResult(UpdateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Putmetadata

> Source: [Putmetadata](src/AmazonInteractiveVideoService/Api/Putmetadata.cs)

<details>
<summary><code>Task&lt;string&gt; PutMetadata(PutMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Inserts metadata into the active stream of the specified channel. At most 5 requests per second per channel are allowed, each with a maximum 1 KB payload. (If 5 TPS is not sufficient for your needs, we recommend batching your data into a single PutMetadata call.) At most 155 requests per second per account are allowed. Also see Embedding Metadata within a Video Stream in the Amazon IVS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Putmetadata.PutMetadata(new PutMetadataOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<PutMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Putmetadata.PutMetadataAsResult(new PutMetadataOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetadataOperationRequest](src/AmazonInteractiveVideoService/Requests/Putmetadata/PutMetadataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[PutMetadataError](src/AmazonInteractiveVideoService/Errors/PutMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, PutMetadataError&gt;&gt; PutMetadataAsResult(PutMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Startviewersessionrevocation

> Source: [Startviewersessionrevocation](src/AmazonInteractiveVideoService/Api/Startviewersessionrevocation.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartViewerSessionRevocation(StartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the process of revoking the viewer session associated with a specified channel ARN and viewer ID. Optionally, you can provide a version to revoke viewer sessions less than and including that version. For instructions on associating a viewer ID with a viewer session, see Setting Up Private Channels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Startviewersessionrevocation.StartViewerSessionRevocation(
        new StartViewerSessionRevocationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartViewerSessionRevocationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Startviewersessionrevocation.StartViewerSessionRevocationAsResult(
    new StartViewerSessionRevocationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartViewerSessionRevocationOperationRequest](src/AmazonInteractiveVideoService/Requests/Startviewersessionrevocation/StartViewerSessionRevocationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[StartViewerSessionRevocationError](src/AmazonInteractiveVideoService/Errors/StartViewerSessionRevocationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StartViewerSessionRevocationError&gt;&gt; StartViewerSessionRevocationAsResult(StartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Stopstream

> Source: [Stopstream](src/AmazonInteractiveVideoService/Api/Stopstream.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopStream(StopStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disconnects the incoming RTMPS stream for the specified channel. Can be used in conjunction with DeleteStreamKey to prevent further streaming to a channel. Many streaming client-software libraries automatically reconnect a dropped RTMPS session, so to stop the stream permanently, you may want to first revoke the streamKey attached to the channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stopstream.StopStream(new StopStreamOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopStreamError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Stopstream.StopStreamAsResult(new StopStreamOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopStreamOperationRequest](src/AmazonInteractiveVideoService/Requests/Stopstream/StopStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[StopStreamError](src/AmazonInteractiveVideoService/Errors/StopStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopStreamError&gt;&gt; StopStreamAsResult(StopStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonInteractiveVideoService/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about Amazon Web Services tags for the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonInteractiveVideoService/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonInteractiveVideoService/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonInteractiveVideoService/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates tags for the Amazon Web Services resource with the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonInteractiveVideoService/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonInteractiveVideoService/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from the resource with the specified ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonInteractiveVideoService/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonInteractiveVideoService/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Updatechannel

> Source: [Updatechannel](src/AmazonInteractiveVideoService/Api/Updatechannel.cs)

<details>
<summary><code>Task&lt;UpdateChannelResponse&gt; UpdateChannel(UpdateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a channel's configuration. Live channels cannot be updated. You must stop the ongoing stream, update the channel, and restart the stream for the changes to take effect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Updatechannel.UpdateChannel(new UpdateChannelOperationRequest());
    // TODO: Handle 'response' of type UpdateChannelResponse
}
catch (ApiException<UpdateChannelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Updatechannel.UpdateChannelAsResult(new UpdateChannelOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateChannelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateChannelOperationRequest](src/AmazonInteractiveVideoService/Requests/Updatechannel/UpdateChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateChannelResponse](src/AmazonInteractiveVideoService/Models/UpdateChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInteractiveVideoService/Core/Exceptions/ApiException.cs)&lt;[UpdateChannelError](src/AmazonInteractiveVideoService/Errors/UpdateChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateChannelResponse, UpdateChannelError&gt;&gt; UpdateChannelAsResult(UpdateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

