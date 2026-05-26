export interface Book {
  isbn: string
  title: string
  owner: string
}

export interface Category {
  id: string
  name: string
  books: Book[]
}
