# IsbnApi

All URIs are relative to *http://localhost:5186*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**apiIsbnIsbnGet**](IsbnApi.md#apiisbnisbnget) | **GET** /api/isbn/{isbn} | Look up a book by ISBN |



## apiIsbnIsbnGet

> IsbnLookupResponse apiIsbnIsbnGet(isbn)

Look up a book by ISBN

Retrieves book metadata from an ISBN lookup service.

### Example

```ts
import {
  Configuration,
  IsbnApi,
} from '';
import type { ApiIsbnIsbnGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new IsbnApi(config);

  const body = {
    // string | The ISBN of the book to look up.
    isbn: isbn_example,
  } satisfies ApiIsbnIsbnGetRequest;

  try {
    const data = await api.apiIsbnIsbnGet(body);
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
| **isbn** | `string` | The ISBN of the book to look up. | [Defaults to `undefined`] |

### Return type

[**IsbnLookupResponse**](IsbnLookupResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Book metadata found for the given ISBN. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

