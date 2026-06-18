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
  title: string
  cover: string
  genreId: number | null
  owner: User
  loanedTo: User | null
  isBookmarked: boolean
  author?: string
  isbn?: number
  description?: string
}

export interface GroupedBooks extends Genre {
  books: Book[]
}