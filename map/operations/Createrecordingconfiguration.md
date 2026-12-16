<!-- Generated file — do not edit; regenerated with the SDK. -->

# Createrecordingconfiguration — operations

Accessor: `client.Createrecordingconfiguration` · Source: `src/AmazonInteractiveVideoService/Api/Createrecordingconfiguration.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecordingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRecordingConfiguration(CreateRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRecordingConfigurationResponse`
- **Result**: `Task<ApiResult<CreateRecordingConfigurationResponse, CreateRecordingConfigurationError>> CreateRecordingConfigurationAsResult(CreateRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRecordingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecordingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Createrecordingconfiguration/CreateRecordingConfigurationOperationRequest.cs` |
| `CreateRecordingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateRecordingConfigurationRequest.cs` |
| `CreateRecordingConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateRecordingConfigurationResponse.cs` |
| `CreateRecordingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateRecordingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

