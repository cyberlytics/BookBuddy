
# CreateBookRequest


## Properties

Name | Type
------------ | -------------
`ownerId` | [BooksIdGetIdParameter](BooksIdGetIdParameter.md)
`title` | string
`author` | string
`isbn` | string
`description` | string

## Example

```typescript
import type { CreateBookRequest } from ''

// TODO: Update the object below with actual values
const example = {
  "ownerId": null,
  "title": null,
  "author": null,
  "isbn": null,
  "description": null,
} satisfies CreateBookRequest

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as CreateBookRequest
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


