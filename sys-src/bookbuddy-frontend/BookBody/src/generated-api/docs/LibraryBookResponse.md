
# LibraryBookResponse


## Properties

Name | Type
------------ | -------------
`bookId` | [BooksIdGetIdParameter](BooksIdGetIdParameter.md)
`ownerId` | [BooksIdGetIdParameter](BooksIdGetIdParameter.md)
`username` | string
`title` | string
`author` | string
`isbn` | string
`loanedToId` | [LibraryBookResponseLoanedToId](LibraryBookResponseLoanedToId.md)
`loanedToUsername` | string

## Example

```typescript
import type { LibraryBookResponse } from ''

// TODO: Update the object below with actual values
const example = {
  "bookId": null,
  "ownerId": null,
  "username": null,
  "title": null,
  "author": null,
  "isbn": null,
  "loanedToId": null,
  "loanedToUsername": null,
} satisfies LibraryBookResponse

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as LibraryBookResponse
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


