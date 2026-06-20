
# IsbnLookupResponse

Book metadata returned from an ISBN lookup.

## Properties

Name | Type
------------ | -------------
`title` | string
`author` | string
`isbn` | string
`description` | string
`cover` | string

## Example

```typescript
import type { IsbnLookupResponse } from ''

// TODO: Update the object below with actual values
const example = {
  "title": null,
  "author": null,
  "isbn": null,
  "description": null,
  "cover": null,
} satisfies IsbnLookupResponse

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as IsbnLookupResponse
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


