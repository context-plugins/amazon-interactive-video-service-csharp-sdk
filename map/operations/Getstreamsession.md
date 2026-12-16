<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getstreamsession — operations

Accessor: `client.Getstreamsession` · Source: `src/AmazonInteractiveVideoService/Api/Getstreamsession.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStreamSession

- **Auth**: `options.Sigv4`
- **Signature**: `GetStreamSession(GetStreamSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStreamSessionResponse`
- **Result**: `Task<ApiResult<GetStreamSessionResponse, GetStreamSessionError>> GetStreamSessionAsResult(GetStreamSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStreamSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamSessionOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Getstreamsession/GetStreamSessionOperationRequest.cs` |
| `GetStreamSessionRequest` | `src/AmazonInteractiveVideoService/Models/GetStreamSessionRequest.cs` |
| `GetStreamSessionResponse` | `src/AmazonInteractiveVideoService/Models/GetStreamSessionResponse.cs` |
| `GetStreamSessionError` | `src/AmazonInteractiveVideoService/Errors/GetStreamSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

