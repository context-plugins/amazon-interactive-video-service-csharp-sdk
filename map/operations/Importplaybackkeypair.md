<!-- Generated file — do not edit; regenerated with the SDK. -->

# Importplaybackkeypair — operations

Accessor: `client.Importplaybackkeypair` · Source: `src/AmazonInteractiveVideoService/Api/Importplaybackkeypair.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ImportPlaybackKeyPair

- **Auth**: `options.Sigv4`
- **Signature**: `ImportPlaybackKeyPair(ImportPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ImportPlaybackKeyPairResponse`
- **Result**: `Task<ApiResult<ImportPlaybackKeyPairResponse, ImportPlaybackKeyPairError>> ImportPlaybackKeyPairAsResult(ImportPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportPlaybackKeyPairError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportPlaybackKeyPairOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Importplaybackkeypair/ImportPlaybackKeyPairOperationRequest.cs` |
| `ImportPlaybackKeyPairRequest` | `src/AmazonInteractiveVideoService/Models/ImportPlaybackKeyPairRequest.cs` |
| `ImportPlaybackKeyPairResponse` | `src/AmazonInteractiveVideoService/Models/ImportPlaybackKeyPairResponse.cs` |
| `ImportPlaybackKeyPairError` | `src/AmazonInteractiveVideoService/Errors/ImportPlaybackKeyPairError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

