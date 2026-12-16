<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getstreamkey — operations

Accessor: `client.Getstreamkey` · Source: `src/AmazonInteractiveVideoService/Api/Getstreamkey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStreamKey

- **Auth**: `options.Sigv4`
- **Signature**: `GetStreamKey(GetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStreamKeyResponse`
- **Result**: `Task<ApiResult<GetStreamKeyResponse, GetStreamKeyError>> GetStreamKeyAsResult(GetStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStreamKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Getstreamkey/GetStreamKeyOperationRequest.cs` |
| `GetStreamKeyRequest` | `src/AmazonInteractiveVideoService/Models/GetStreamKeyRequest.cs` |
| `GetStreamKeyResponse` | `src/AmazonInteractiveVideoService/Models/GetStreamKeyResponse.cs` |
| `GetStreamKeyError` | `src/AmazonInteractiveVideoService/Errors/GetStreamKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

