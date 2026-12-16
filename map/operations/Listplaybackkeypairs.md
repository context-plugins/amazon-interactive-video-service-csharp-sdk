<!-- Generated file — do not edit; regenerated with the SDK. -->

# Listplaybackkeypairs — operations

Accessor: `client.Listplaybackkeypairs` · Source: `src/AmazonInteractiveVideoService/Api/Listplaybackkeypairs.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListPlaybackKeyPairs

- **Auth**: `options.Sigv4`
- **Signature**: `ListPlaybackKeyPairs(ListPlaybackKeyPairsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPlaybackKeyPairsResponse`
- **Result**: `Task<ApiResult<ListPlaybackKeyPairsResponse, ListPlaybackKeyPairsError>> ListPlaybackKeyPairsAsResult(ListPlaybackKeyPairsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPlaybackKeyPairsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPlaybackKeyPairsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Listplaybackkeypairs/ListPlaybackKeyPairsOperationRequest.cs` |
| `ListPlaybackKeyPairsRequest` | `src/AmazonInteractiveVideoService/Models/ListPlaybackKeyPairsRequest.cs` |
| `ListPlaybackKeyPairsResponse` | `src/AmazonInteractiveVideoService/Models/ListPlaybackKeyPairsResponse.cs` |
| `ListPlaybackKeyPairsError` | `src/AmazonInteractiveVideoService/Errors/ListPlaybackKeyPairsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

