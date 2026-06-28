import type { Book, Genre, User } from '@/types'
import {
  BookApi,
  Configuration,
  FriendsApi,
  GenreApi,
  MeApi,
  type Book as ApiBook,
  type UserResponse,
  AuthApi,
  type UpdateBookRequest,
  type CreateBookRequest,
} from '@/generated-api'

const configuration = new Configuration({
  basePath: import.meta.env.VITE_API_BASE ?? '',
  accessToken: () => localStorage.getItem('token') ?? '',
})

const meApi = new MeApi(configuration)
const friendsApi = new FriendsApi(configuration)
const genreApi = new GenreApi(configuration)
const bookApi = new BookApi(configuration)
const authApi = new AuthApi(configuration)

const toUser = (u: UserResponse): User => ({
  id: u.userId,
  username: u.username,
  displayName: u.displayName ?? null,
})

const toBook = (b: ApiBook): Book => ({
  id: b.bookId,
  owner: toUser(b.owner),
  title: b.title,
  author: b.author,
  isbn: b.isbn ?? null,
  description: b.description ?? null,
  genreId: b.genreId ?? null,
  cover: b.cover ?? '',
  loanTo: b.loanTo ? toUser(b.loanTo) : null,
  isMarked: b.isMarked,
})

//meApi
export const fetchMe = (): Promise<User> => meApi.apiMeGet().then(toUser)
export const fetchMeDelete = (): Promise<void> => meApi.apiMeDelete()
export const fetchMePatch = (
  password?: string | null,
  displayName?: string | null,
): Promise<void> =>
  meApi.apiMePatch({
    updateMeRequest: { password, displayName },
  })

//friends Api
export const fetchFriends = (): Promise<User[]> =>
  friendsApi.apiFriendsGet().then((friends) => friends.map(toUser))

export const fetchFriendsAdd = (username: string): Promise<void> =>
  friendsApi.apiFriendsPost({ addFriendRequest: { username } })

export const fetchFriendsIdDelete = (id: number): Promise<void> =>
  friendsApi.apiFriendsIdDelete({ id })

//GenreApi
export const fetchGenres = (): Promise<Genre[]> =>
  genreApi.apiGenresGet().then((genres) => genres.map((g) => ({ id: g.genreId, name: g.name })))

//bookApi
export const fetchBooks = (): Promise<Book[]> =>
  bookApi.apiBooksGet().then((books) => books.map(toBook))

export const fetchBookIdGet = (id: number): Promise<Book> =>
  bookApi.apiBooksIdGet({ id }).then((book) => toBook(book))

export const fetchBookIdDelete = (id: number): Promise<void> => bookApi.apiBooksIdDelete({ id })

export const fetchBookIdPatch = (id: number, book: UpdateBookRequest): Promise<void> =>
  bookApi.apiBooksIdPatch({ id: id, updateBookRequest: book })

export const fetchBookPost = (book: CreateBookRequest): Promise<{ bookId: number }> =>
  bookApi.apiBooksPost({ createBookRequest: book })

export const fetchBookLoanPost = (id: number, userId: number): Promise<void> =>
  bookApi.apiBooksIdLoanPost({ id: id, loanRequest: { userId: userId } })

export const fetchBookLoanDelete = (id: number): Promise<void> =>
  bookApi.apiBooksIdLoanDelete({ id })

//authApi
export const fetchAuthLogout = (): Promise<void> =>
  authApi
    .apiAuthLogoutPost()
    .then(() => localStorage.removeItem('token'))

export const fetchAuthLogin = (username: string, password: string): Promise<void> =>
  authApi
    .apiAuthLoginPost({ loginRequest: { username: username, password: password } })
    .then((response) => localStorage.setItem('token', response.token))

export const fetchAuthRegister = (
  username: string, displayname: string, password: string,
): Promise<void> =>
  authApi
    .apiAuthRegisterPost({
      registerRequest: { username: username, displayName: displayname, password: password },
    })
    .then((response) => localStorage.setItem('token', response.token))

export const fetchIsbnLookup = async (isbn: string): Promise<{ title?: string; author?: string; cover?: string }> => {
  const response = await fetch(
    `https://openlibrary.org/api/books?bibkeys=ISBN:${isbn}&format=json&jscmd=data`,
  )
  if (!response.ok) throw new Error('Fehler beim ISBN-Lookup')
  const data = await response.json()
  const book = data[`ISBN:${isbn}`]
  if (!book) throw new Error('ISBN nicht gefunden')
  return {
    title: book.title,
    author: book.authors?.[0]?.name,
    cover: book.cover?.large ?? book.cover?.medium ?? undefined,
  }
}

//other Api
export const fetchBookDetails = async (isbn: string) => {
  const response = await fetch(`https://openlibrary.org/api/volumes/brief/isbn/${isbn}.json`)
  if (!response.ok) {
    throw new Error('Netzwerkantwort war nicht ok')
  }
  const data = await response.json()
  return data.records[data.items[0]?.fromRecord]
}
