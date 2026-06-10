
# Book


## Properties

Name | Type
------------ | -------------
`bookID` | [BooksIdGetIdParameter](BooksIdGetIdParameter.md)
`ownerID` | [BooksIdGetIdParameter](BooksIdGetIdParameter.md)
`title` | string
`author` | string
`isbn` | string
`description` | string
`createdAt` | Date

## Example

```typescript
import type { Book } from ''

// TODO: Update the object below with actual values
const example = {
  "bookID": null,
  "ownerID": null,
  "title": null,
  "author": null,
  "isbn": null,
  "description": null,
  "createdAt": null,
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


