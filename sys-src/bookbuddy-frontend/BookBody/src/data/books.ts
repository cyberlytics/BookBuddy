import { getBooksApi, type Book } from '@/services/mockApi.ts'

let books: Book[]=[]

export async function getUser(): Promise<Book[]> {
  if (books.length == 0) {
    try {
      books = (await getBooksApi()) as Book[] ?? []
    } catch (error) {
      console.error('Error loading friends:', error)
    }
  }
  return books
}


export const coverUrl = (isbn: string): string =>
  `https://covers.openlibrary.org/b/isbn/${isbn}-L.jpg`

export const bookUrl = (isbn: string): string =>
  `https://openlibrary.org/api/volumes/brief/isbn/${isbn}.json`
