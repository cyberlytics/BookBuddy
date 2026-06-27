# BookApi

All URIs are relative to *http://localhost:5186*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**apiBooksGet**](BookApi.md#apibooksget) | **GET** /api/books | List books |
| [**apiBooksIdDelete**](BookApi.md#apibooksiddelete) | **DELETE** /api/books/{id} | Delete a book |
| [**apiBooksIdGet**](BookApi.md#apibooksidget) | **GET** /api/books/{id} | Get a book by ID |
| [**apiBooksIdLoanDelete**](BookApi.md#apibooksidloandelete) | **DELETE** /api/books/{id}/loan | Return a loaned book |
| [**apiBooksIdLoanPost**](BookApi.md#apibooksidloanpost) | **POST** /api/books/{id}/loan | Loan a book |
| [**apiBooksIdPatch**](BookApi.md#apibooksidpatch) | **PATCH** /api/books/{id} | Update a book |
| [**apiBooksPost**](BookApi.md#apibookspost) | **POST** /api/books | Create a book |



## apiBooksGet

> Array&lt;Book&gt; apiBooksGet()

List books

Returns all books visible to the authenticated user.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  try {
    const data = await api.apiBooksGet();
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

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of books. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiBooksIdDelete

> apiBooksIdDelete(id)

Delete a book

Removes a book from the authenticated user\&#39;s collection.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksIdDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  const body = {
    // number | The unique ID of the book.
    id: 56,
  } satisfies ApiBooksIdDeleteRequest;

  try {
    const data = await api.apiBooksIdDelete(body);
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
| **id** | `number` | The unique ID of the book. | [Defaults to `undefined`] |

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
| **204** | Book deleted successfully. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiBooksIdGet

> Book apiBooksIdGet(id)

Get a book by ID

Returns details for a specific book.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksIdGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  const body = {
    // number | The unique ID of the book.
    id: 56,
  } satisfies ApiBooksIdGetRequest;

  try {
    const data = await api.apiBooksIdGet(body);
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
| **id** | `number` | The unique ID of the book. | [Defaults to `undefined`] |

### Return type

[**Book**](Book.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Book details returned successfully. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiBooksIdLoanDelete

> apiBooksIdLoanDelete(id)

Return a loaned book

Removes the current loan information from a book.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksIdLoanDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  const body = {
    // number | The unique ID of the book.
    id: 56,
  } satisfies ApiBooksIdLoanDeleteRequest;

  try {
    const data = await api.apiBooksIdLoanDelete(body);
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
| **id** | `number` | The unique ID of the book. | [Defaults to `undefined`] |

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
| **204** | Loan removed successfully. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiBooksIdLoanPost

> apiBooksIdLoanPost(id, loanRequest)

Loan a book

Marks a book as loaned to another user.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksIdLoanPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  const body = {
    // number | The unique ID of the book.
    id: 56,
    // LoanRequest | The user who will receive the loaned book.
    loanRequest: {"userId":2},
  } satisfies ApiBooksIdLoanPostRequest;

  try {
    const data = await api.apiBooksIdLoanPost(body);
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
| **id** | `number` | The unique ID of the book. | [Defaults to `undefined`] |
| **loanRequest** | [LoanRequest](LoanRequest.md) | The user who will receive the loaned book. | |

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
| **200** | Book loan registered successfully. |  -  |
| **400** | Bad Request — the request contains invalid, malformed, or missing fields. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiBooksIdPatch

> apiBooksIdPatch(id, updateBookRequest)

Update a book

Updates one or more properties of an existing book.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksIdPatchRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  const body = {
    // number | The unique ID of the book.
    id: 56,
    // UpdateBookRequest | Fields to update for the book.
    updateBookRequest: {"title":"The Hobbit","author":"J.R.R. Tolkien","isbn":"978-3-608-93271-8","description":"Fantasy classic","genreId":null,"cover":"https://covers.openlibrary.org/b/isbn/978-3-608-93271-8-L.jpg","isMarked":true},
  } satisfies ApiBooksIdPatchRequest;

  try {
    const data = await api.apiBooksIdPatch(body);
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
| **id** | `number` | The unique ID of the book. | [Defaults to `undefined`] |
| **updateBookRequest** | [UpdateBookRequest](UpdateBookRequest.md) | Fields to update for the book. | |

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
| **200** | Book updated successfully. |  -  |
| **400** | Bad Request — the request contains invalid, malformed, or missing fields. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiBooksPost

> CreateBookResponse apiBooksPost(createBookRequest)

Create a book

Adds a new book to the authenticated user\&#39;s collection.

### Example

```ts
import {
  Configuration,
  BookApi,
} from '';
import type { ApiBooksPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new BookApi(config);

  const body = {
    // CreateBookRequest | Data for the book to create.
    createBookRequest: {"title":"Der Hobbit","author":"J.R.R. Tolkien","isbn":"978-3-608-93271-8","description":null,"genreId":null,"cover":"https://covers.openlibrary.org/b/isbn/978-3-608-93271-8-L.jpg"},
  } satisfies ApiBooksPostRequest;

  try {
    const data = await api.apiBooksPost(body);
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
| **createBookRequest** | [CreateBookRequest](CreateBookRequest.md) | Data for the book to create. | |

### Return type

[**CreateBookResponse**](CreateBookResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: `application/json`
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Book created successfully. |  -  |
| **400** | Bad Request — the request contains invalid, malformed, or missing fields. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

