export interface Book {
  isbn: string
  title: string
  owner: string
}

export interface Genre {
  id: string
  name: string
  books: Book[]
}
