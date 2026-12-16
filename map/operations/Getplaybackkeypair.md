<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getplaybackkeypair — operations

Accessor: `client.Getplaybackkeypair` · Source: `src/AmazonInteractiveVideoService/Api/Getplaybackkeypair.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPlaybackKeyPair

- **Auth**: `options.Sigv4`
- **Signature**: `GetPlaybackKeyPair(GetPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPlaybackKeyPairResponse`
- **Result**: `Task<ApiResult<GetPlaybackKeyPairResponse, GetPlaybackKeyPairError>> GetPlaybackKeyPairAsResult(GetPlaybackKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPlaybackKeyPairError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPlaybackKeyPairOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Getplaybackkeypair/GetPlaybackKeyPairOperationRequest.cs` |
| `GetPlaybackKeyPairRequest` | `src/AmazonInteractiveVideoService/Models/GetPlaybackKeyPairRequest.cs` |
| `GetPlaybackKeyPairResponse` | `src/AmazonInteractiveVideoService/Models/GetPlaybackKeyPairResponse.cs` |
| `GetPlaybackKeyPairError` | `src/AmazonInteractiveVideoService/Errors/GetPlaybackKeyPairError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

