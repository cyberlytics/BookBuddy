# IsbnApi

All URIs are relative to *http://localhost:5000*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**isbnIsbnGet**](IsbnApi.md#isbnisbnget) | **GET** /isbn/{isbn} |  |



## isbnIsbnGet

> IsbnLookupResponse isbnIsbnGet(isbn)



### Example

```ts
import {
  Configuration,
  IsbnApi,
} from '';
import type { IsbnIsbnGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new IsbnApi();

  const body = {
    // string
    isbn: isbn_example,
  } satisfies IsbnIsbnGetRequest;

  try {
    const data = await api.isbnIsbnGet(body);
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
| **isbn** | `string` |  | [Defaults to `undefined`] |

### Return type

[**IsbnLookupResponse**](IsbnLookupResponse.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `text/plain`, `application/json`, `text/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

