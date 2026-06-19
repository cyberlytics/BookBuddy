# FriendsApi

All URIs are relative to *http://localhost:5000*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**usersUseridFriendsFriendidDelete**](FriendsApi.md#usersuseridfriendsfriendiddelete) | **DELETE** /users/{userid}/friends/{friendid} |  |
| [**usersUseridFriendsGet**](FriendsApi.md#usersuseridfriendsget) | **GET** /users/{userid}/friends |  |
| [**usersUseridFriendsPost**](FriendsApi.md#usersuseridfriendspost) | **POST** /users/{userid}/friends |  |



## usersUseridFriendsFriendidDelete

> usersUseridFriendsFriendidDelete(userid, friendid)



### Example

```ts
import {
  Configuration,
  FriendsApi,
} from '';
import type { UsersUseridFriendsFriendidDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new FriendsApi();

  const body = {
    // number
    userid: 56,
    // number
    friendid: 56,
  } satisfies UsersUseridFriendsFriendidDeleteRequest;

  try {
    const data = await api.usersUseridFriendsFriendidDelete(body);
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
| **userid** | `number` |  | [Defaults to `undefined`] |
| **friendid** | `number` |  | [Defaults to `undefined`] |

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


## usersUseridFriendsGet

> Array&lt;FriendResponse&gt; usersUseridFriendsGet(userid)



### Example

```ts
import {
  Configuration,
  FriendsApi,
} from '';
import type { UsersUseridFriendsGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new FriendsApi();

  const body = {
    // number
    userid: 56,
  } satisfies UsersUseridFriendsGetRequest;

  try {
    const data = await api.usersUseridFriendsGet(body);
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
| **userid** | `number` |  | [Defaults to `undefined`] |

### Return type

[**Array&lt;FriendResponse&gt;**](FriendResponse.md)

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


## usersUseridFriendsPost

> usersUseridFriendsPost(userid, addFriendRequest)



### Example

```ts
import {
  Configuration,
  FriendsApi,
} from '';
import type { UsersUseridFriendsPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new FriendsApi();

  const body = {
    // number
    userid: 56,
    // AddFriendRequest
    addFriendRequest: ...,
  } satisfies UsersUseridFriendsPostRequest;

  try {
    const data = await api.usersUseridFriendsPost(body);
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
| **userid** | `number` |  | [Defaults to `undefined`] |
| **addFriendRequest** | [AddFriendRequest](AddFriendRequest.md) |  | |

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

