# BookApi

All URIs are relative to *http://localhost:5000*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**booksBookidLoanDelete**](BookApi.md#booksbookidloandelete) | **DELETE** /books/{bookid}/loan |  |
| [**booksBookidLoanPost**](BookApi.md#booksbookidloanpost) | **POST** /books/{bookid}/loan |  |
| [**booksBookidPatch**](BookApi.md#booksbookidpatch) | **PATCH** /books/{bookid} |  |
| [**booksGet**](BookApi.md#booksget) | **GET** /books |  |
| [**booksIdGet**](BookApi.md#booksidget) | **GET** /books/{id} |  |
| [**booksPost**](BookApi.md#bookspost) | **POST** /books |  |



## booksBookidLoanDelete

> booksBookidLoanDelete(bookid)



### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { BooksBookidLoanDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new BookApi();

  const body = {
    // number
    bookid: 56,
  } satisfies BooksBookidLoanDeleteRequest;

  try {
    const data = await api.booksBookidLoanDelete(body);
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
| **bookid** | `number` |  | [Defaults to `undefined`] |

### Return type

`void` (Empty response body)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## booksBookidLoanPost

> booksBookidLoanPost(bookid, loanRequest)



### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { BooksBookidLoanPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new BookApi();

  const body = {
    // number
    bookid: 56,
    // LoanRequest
    loanRequest: ...,
  } satisfies BooksBookidLoanPostRequest;

  try {
    const data = await api.booksBookidLoanPost(body);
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
| **bookid** | `number` |  | [Defaults to `undefined`] |
| **loanRequest** | [LoanRequest](LoanRequest.md) |  | |

### Return type

`void` (Empty response body)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: `application/json`, `text/json`, `application/*+json`
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## booksBookidPatch

> booksBookidPatch(bookid, updateBookRequest)



### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { BooksBookidPatchRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new BookApi();

  const body = {
    // number
    bookid: 56,
    // UpdateBookRequest
    updateBookRequest: ...,
  } satisfies BooksBookidPatchRequest;

  try {
    const data = await api.booksBookidPatch(body);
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
| **bookid** | `number` |  | [Defaults to `undefined`] |
| **updateBookRequest** | [UpdateBookRequest](UpdateBookRequest.md) |  | |

### Return type

`void` (Empty response body)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: `application/json`, `text/json`, `application/*+json`
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## booksGet

> Array&lt;Book&gt; booksGet()



### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { BooksGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new BookApi();

  try {
    const data = await api.booksGet();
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

[**Array&lt;Book&gt;**](Book.md)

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


## booksIdGet

> Book booksIdGet(id)



### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { BooksIdGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new BookApi();

  const body = {
    // BooksIdGetIdParameter
    id: 56,
  } satisfies BooksIdGetRequest;

  try {
    const data = await api.booksIdGet(body);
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
| **id** | [](.md) |  | [Defaults to `undefined`] |

### Return type

[**Book**](Book.md)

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


## booksPost

> CreateBookResponse booksPost(createBookRequest)



### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { BooksPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new BookApi();

  const body = {
    // CreateBookRequest
    createBookRequest: ...,
  } satisfies BooksPostRequest;

  try {
    const data = await api.booksPost(body);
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
| **createBookRequest** | [CreateBookRequest](CreateBookRequest.md) |  | |

### Return type

[**CreateBookResponse**](CreateBookResponse.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: `application/json`, `text/json`, `application/*+json`
- **Accept**: `text/plain`, `application/json`, `text/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

