<!-- Generated file — do not edit; regenerated with the SDK. -->

# Specifications — operations

Accessor: `client.Specifications` · Source: `src/Carsxe/Api/Specifications.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetInternationalVinDecoder

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetInternationalVinDecoder(GetInternationalVinDecoderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Vin`
- **Query params (wire ← C#)**: `vin` ← `Vin`
- **Returns**: `V1InternationalVinDecoderResponse`
- **Error**: `ApiException<GetInternationalVinDecoderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInternationalVinDecoderRequest` | `src/Carsxe/Requests/Specifications/GetInternationalVinDecoderRequest.cs` |
| `V1InternationalVinDecoderResponse` | `src/Carsxe/Models/V1InternationalVinDecoderResponse.cs` |
| `GetInternationalVinDecoderError` | `src/Carsxe/Errors/GetInternationalVinDecoderError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### GetVehicleSpecs

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetVehicleSpecs(GetVehicleSpecsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Vin`
- **Query params (wire ← C#)**: `vin` ← `Vin`, `format` ← `Format`, `deepdata` ← `Deepdata`, `disableIntVINDecoding` ← `DisableIntVinDecoding`
- **Returns**: `SpecsResponse`
- **Error**: `ApiException<GetVehicleSpecsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVehicleSpecsRequest` | `src/Carsxe/Requests/Specifications/GetVehicleSpecsRequest.cs` |
| `FormatVariantJgsrfi` | `src/Carsxe/Models/Enums/FormatVariantJgsrfi.cs` |
| `DeepdataGetVehicleSpecs` | `src/Carsxe/Models/Enums/DeepdataGetVehicleSpecs.cs` |
| `DisableIntVinDecodingGetVehicleSpecs` | `src/Carsxe/Models/Enums/DisableIntVinDecodingGetVehicleSpecs.cs` |
| `SpecsResponse` | `src/Carsxe/Models/SpecsResponse.cs` |
| `GetVehicleSpecsError` | `src/Carsxe/Errors/GetVehicleSpecsError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

