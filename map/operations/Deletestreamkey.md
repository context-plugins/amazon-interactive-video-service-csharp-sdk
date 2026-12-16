<!-- Generated file — do not edit; regenerated with the SDK. -->

# Deletestreamkey — operations

Accessor: `client.Deletestreamkey` · Source: `src/AmazonInteractiveVideoService/Api/Deletestreamkey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteStreamKey

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStreamKey(DeleteStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteStreamKeyError>> DeleteStreamKeyAsResult(DeleteStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteStreamKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStreamKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Deletestreamkey/DeleteStreamKeyOperationRequest.cs` |
| `DeleteStreamKeyRequest` | `src/AmazonInteractiveVideoService/Models/DeleteStreamKeyRequest.cs` |
| `DeleteStreamKeyError` | `src/AmazonInteractiveVideoService/Errors/DeleteStreamKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

