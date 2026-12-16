<!-- Generated file — do not edit; regenerated with the SDK. -->

# Deleteplaybackkeypair — operations

Accessor: `client.Deleteplaybackkeypair` · Source: `src/AmazonInteractiveVideoService/Api/Deleteplaybackkeypair.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePlaybackKeyPair

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePlaybackKeyPair(DeletePlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePlaybackKeyPairError>> DeletePlaybackKeyPairAsResult(DeletePlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePlaybackKeyPairError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePlaybackKeyPairOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Deleteplaybackkeypair/DeletePlaybackKeyPairOperationRequest.cs` |
| `DeletePlaybackKeyPairRequest` | `src/AmazonInteractiveVideoService/Models/DeletePlaybackKeyPairRequest.cs` |
| `DeletePlaybackKeyPairError` | `src/AmazonInteractiveVideoService/Errors/DeletePlaybackKeyPairError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

