# MeApi

All URIs are relative to *http://localhost:5186*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**apiMeDelete**](MeApi.md#apimedelete) | **DELETE** /api/me | Delete current user |
| [**apiMeGet**](MeApi.md#apimeget) | **GET** /api/me | Get current user |
| [**apiMePatch**](MeApi.md#apimepatch) | **PATCH** /api/me | Update current user |



## apiMeDelete

> apiMeDelete()

Delete current user

Deletes the authenticated user\&#39;s account.

### Example

```ts
import {
  Configuration,
  MeApi,
} from '';
import type { ApiMeDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new MeApi(config);

  try {
    const data = await api.apiMeDelete();
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters

This endpoint does not need any parameter.

### Return type

`void` (Empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | User account deleted successfully. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiMeGet

> UserResponse apiMeGet()

Get current user

Returns the currently authenticated user\&#39;s profile.

### Example

```ts
import {
  Configuration,
  MeApi,
} from '';
import type { ApiMeGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new MeApi(config);

  try {
    const data = await api.apiMeGet();
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters

This endpoint does not need any parameter.

### Return type

[**UserResponse**](UserResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Current user profile returned successfully. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiMePatch

> apiMePatch(updateMeRequest)

Update current user

Updates the authenticated user\&#39;s password and/or display name.

### Example

```ts
import {
  Configuration,
  MeApi,
} from '';
import type { ApiMePatchRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new MeApi(config);

  const body = {
    // UpdateMeRequest | Fields to update for the current user.
    updateMeRequest: {"password":"newSecret123","displayName":"Alice Smith"},
  } satisfies ApiMePatchRequest;

  try {
    const data = await api.apiMePatch(body);
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters


| Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **updateMeRequest** | [UpdateMeRequest](UpdateMeRequest.md) | Fields to update for the current user. | |

### Return type

`void` (Empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: `application/json`
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | User profile updated successfully. |  -  |
| **400** | Bad Request — the request contains invalid, malformed, or missing fields. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

