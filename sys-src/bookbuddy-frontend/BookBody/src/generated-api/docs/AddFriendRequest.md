
# AddFriendRequest

Request payload for adding a user as a friend by username.

## Properties

Name | Type
------------ | -------------
`username` | string

## Example

```typescript
import type { AddFriendRequest } from ''

// TODO: Update the object below with actual values
const example = {
  "username": null,
} satisfies AddFriendRequest

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as AddFriendRequest
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


