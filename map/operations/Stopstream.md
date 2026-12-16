<!-- Generated file — do not edit; regenerated with the SDK. -->

# Stopstream — operations

Accessor: `client.Stopstream` · Source: `src/AmazonInteractiveVideoService/Api/Stopstream.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### StopStream

- **Auth**: `options.Sigv4`
- **Signature**: `StopStream(StopStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopStreamError>> StopStreamAsResult(StopStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value)` [404] · `TryGetStreamUnavailable([NotNullWhen(true)] out StreamUnavailable? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopStreamOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Stopstream/StopStreamOperationRequest.cs` |
| `StopStreamRequest` | `src/AmazonInteractiveVideoService/Models/StopStreamRequest.cs` |
| `StopStreamError` | `src/AmazonInteractiveVideoService/Errors/StopStreamError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ChannelNotBroadcasting` | `src/AmazonInteractiveVideoService/Models/ChannelNotBroadcasting.cs` |
| `StreamUnavailable` | `src/AmazonInteractiveVideoService/Models/StreamUnavailable.cs` |

