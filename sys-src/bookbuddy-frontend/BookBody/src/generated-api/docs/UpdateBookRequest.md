
# UpdateBookRequest

Request payload for updating an existing book.

## Properties

Name | Type
------------ | -------------
`title` | string
`author` | string
`isbn` | string
`description` | string
`genreId` | number
`cover` | string
`isMarked` | boolean

## Example

```typescript
import type { UpdateBookRequest } from ''

// TODO: Update the object below with actual values
const example = {
  "title": null,
  "author": null,
  "isbn": null,
  "description": null,
  "genreId": null,
  "cover": null,
  "isMarked": null,
} satisfies UpdateBookRequest

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as UpdateBookRequest
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


