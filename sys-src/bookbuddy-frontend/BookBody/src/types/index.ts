export interface User {
  id: number
  username: string
  displayName: string | null
}

export interface Genre {
  id: number
  name: string
}

export interface Book {
  id: number
  owner: User
  title: string
  author: string
  isbn: string | null
  description: string | null
  genreId: number | null
  cover: string
  loanTo: User | null
  isMarked: boolean
}

export interface GroupedBooks extends Genre {
  books: Book[]
}