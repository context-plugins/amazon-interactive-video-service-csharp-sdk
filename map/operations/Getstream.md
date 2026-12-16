<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getstream — operations

Accessor: `client.Getstream` · Source: `src/AmazonInteractiveVideoService/Api/Getstream.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStream

- **Auth**: `options.Sigv4`
- **Signature**: `GetStream(GetStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStreamResponse`
- **Result**: `Task<ApiResult<GetStreamResponse, GetStreamError>> GetStreamAsResult(GetStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Getstream/GetStreamOperationRequest.cs` |
| `GetStreamRequest` | `src/AmazonInteractiveVideoService/Models/GetStreamRequest.cs` |
| `GetStreamResponse` | `src/AmazonInteractiveVideoService/Models/GetStreamResponse.cs` |
| `GetStreamError` | `src/AmazonInteractiveVideoService/Errors/GetStreamError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ChannelNotBroadcasting` | `src/AmazonInteractiveVideoService/Models/ChannelNotBroadcasting.cs` |

