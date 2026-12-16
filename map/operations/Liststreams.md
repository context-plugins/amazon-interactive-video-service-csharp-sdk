<!-- Generated file — do not edit; regenerated with the SDK. -->

# Liststreams — operations

Accessor: `client.Liststreams` · Source: `src/AmazonInteractiveVideoService/Api/Liststreams.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListStreams

- **Auth**: `options.Sigv4`
- **Signature**: `ListStreams(ListStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListStreamsResponse`
- **Result**: `Task<ApiResult<ListStreamsResponse, ListStreamsError>> ListStreamsAsResult(ListStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Liststreams/ListStreamsOperationRequest.cs` |
| `ListStreamsRequest` | `src/AmazonInteractiveVideoService/Models/ListStreamsRequest.cs` |
| `ListStreamsResponse` | `src/AmazonInteractiveVideoService/Models/ListStreamsResponse.cs` |
| `ListStreamsError` | `src/AmazonInteractiveVideoService/Errors/ListStreamsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

