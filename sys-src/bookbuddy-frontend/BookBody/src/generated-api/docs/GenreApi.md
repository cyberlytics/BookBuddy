# GenreApi

All URIs are relative to *http://localhost:5186*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**apiGenresGet**](GenreApi.md#apigenresget) | **GET** /api/genres | List genres |



## apiGenresGet

> Array&lt;Genre&gt; apiGenresGet()

List genres

Returns all available book genres.

### Example

```ts
import {
  Configuration,
  GenreApi,
} from '';
import type { ApiGenresGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new GenreApi(config);

  try {
    const data = await api.apiGenresGet();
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

[**Array&lt;Genre&gt;**](Genre.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of available genres. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

