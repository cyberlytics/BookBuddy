# FriendsApi

All URIs are relative to *http://localhost:5186*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**apiFriendsGet**](FriendsApi.md#apifriendsget) | **GET** /api/friends | List friends |
| [**apiFriendsIdDelete**](FriendsApi.md#apifriendsiddelete) | **DELETE** /api/friends/{id} | Remove a friend |
| [**apiFriendsPost**](FriendsApi.md#apifriendspost) | **POST** /api/friends | Add a friend |



## apiFriendsGet

> Array&lt;UserResponse&gt; apiFriendsGet()

List friends

Returns the authenticated user\&#39;s friends.

### Example

```ts
import {
  Configuration,
  FriendsApi,
} from '';
import type { ApiFriendsGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new FriendsApi(config);

  try {
    const data = await api.apiFriendsGet();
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

[**Array&lt;UserResponse&gt;**](UserResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of friends. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiFriendsIdDelete

> apiFriendsIdDelete(id)

Remove a friend

Removes a user from the authenticated user\&#39;s friend list.

### Example

```ts
import {
  Configuration,
  FriendsApi,
} from '';
import type { ApiFriendsIdDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new FriendsApi(config);

  const body = {
    // number | The ID of the friend to remove.
    id: 56,
  } satisfies ApiFriendsIdDeleteRequest;

  try {
    const data = await api.apiFriendsIdDelete(body);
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
| **id** | `number` | The ID of the friend to remove. | [Defaults to `undefined`] |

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
| **204** | Friend removed successfully. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## apiFriendsPost

> apiFriendsPost(addFriendRequest)

Add a friend

Adds another user to the authenticated user\&#39;s friend list by username.

### Example

```ts
import {
  Configuration,
  FriendsApi,
} from '';
import type { ApiFriendsPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const config = new Configuration({ 
    // Configure HTTP bearer authorization: bearerAuth
    accessToken: "YOUR BEARER TOKEN",
  });
  const api = new FriendsApi(config);

  const body = {
    // AddFriendRequest | The username of the user to add as a friend.
    addFriendRequest: {"username":"tim_fdsfsdf"},
  } satisfies ApiFriendsPostRequest;

  try {
    const data = await api.apiFriendsPost(body);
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
| **addFriendRequest** | [AddFriendRequest](AddFriendRequest.md) | The username of the user to add as a friend. | |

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
| **200** | Friend added successfully. |  -  |
| **400** | Bad Request — the request contains invalid, malformed, or missing fields. |  -  |
| **401** | Unauthorized — authentication is required or the bearer token is missing, expired, or invalid. |  -  |
| **404** | Not Found — the requested resource does not exist. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

