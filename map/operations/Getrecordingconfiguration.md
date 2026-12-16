<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getrecordingconfiguration — operations

Accessor: `client.Getrecordingconfiguration` · Source: `src/AmazonInteractiveVideoService/Api/Getrecordingconfiguration.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRecordingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetRecordingConfiguration(GetRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetRecordingConfigurationResponse`
- **Result**: `Task<ApiResult<GetRecordingConfigurationResponse, GetRecordingConfigurationError>> GetRecordingConfigurationAsResult(GetRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRecordingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecordingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Getrecordingconfiguration/GetRecordingConfigurationOperationRequest.cs` |
| `GetRecordingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetRecordingConfigurationRequest.cs` |
| `GetRecordingConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetRecordingConfigurationResponse.cs` |
| `GetRecordingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetRecordingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

