<!-- Generated file — do not edit; regenerated with the SDK. -->

# Batchgetstreamkey — operations

Accessor: `client.Batchgetstreamkey` · Source: `src/AmazonInteractiveVideoService/Api/Batchgetstreamkey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetStreamKey

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetStreamKey(BatchGetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetStreamKeyResponse`
- **Result**: `Task<ApiResult<BatchGetStreamKeyResponse, BatchGetStreamKeyError>> BatchGetStreamKeyAsResult(BatchGetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetStreamKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailable([NotNullWhen(true)] out ServiceUnavailable? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetStreamKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Batchgetstreamkey/BatchGetStreamKeyOperationRequest.cs` |
| `BatchGetStreamKeyRequest` | `src/AmazonInteractiveVideoService/Models/BatchGetStreamKeyRequest.cs` |
| `BatchGetStreamKeyResponse` | `src/AmazonInteractiveVideoService/Models/BatchGetStreamKeyResponse.cs` |
| `BatchGetStreamKeyError` | `src/AmazonInteractiveVideoService/Errors/BatchGetStreamKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ServiceUnavailable` | `src/AmazonInteractiveVideoService/Models/ServiceUnavailable.cs` |

