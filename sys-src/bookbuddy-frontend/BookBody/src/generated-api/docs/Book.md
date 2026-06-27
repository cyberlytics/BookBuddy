
# Book

A book owned by a user, optionally loaned to another user.

## Properties

Name | Type
------------ | -------------
`bookId` | number
`owner` | [UserResponse](UserResponse.md)
`title` | string
`author` | string
`isbn` | string
`description` | string
`genreId` | number
`cover` | string
`loanTo` | [UserResponse](UserResponse.md)
`isMarked` | boolean

## Example

```typescript
import type { Book } from ''

// TODO: Update the object below with actual values
const example = {
  "bookId": null,
  "owner": null,
  "title": null,
  "author": null,
  "isbn": null,
  "description": null,
  "genreId": null,
  "cover": null,
  "loanTo": null,
  "isMarked": null,
} satisfies Book

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as Book
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


