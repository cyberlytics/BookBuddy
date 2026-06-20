import type { Book, Genre, User } from '@/types'
import {
  BookApi,
  Configuration,
  FriendsApi,
  GenreApi,
  MeApi,
  type Book as ApiBook,
  type UserResponse,
} from '@/generated-api'

const configuration = new Configuration({
  basePath: import.meta.env.VITE_API_BASE ?? '',
  accessToken: () => localStorage.getItem('token') ?? '',
})

const meApi = new MeApi(configuration)
const friendsApi = new FriendsApi(configuration)
const genreApi = new GenreApi(configuration)
const bookApi = new BookApi(configuration)

const toUser = (u: UserResponse): User => ({
  id: u.userId,
  username: u.username,
  displayName: u.displayName ?? null,
})

const toBook = (b: ApiBook, usersById: Map<number, User>): Book => ({
  id: b.bookId,
  owner: usersById.get(b.ownerId) ?? { id: b.ownerId, username: '', displayName: null },
  title: b.title,
  author: b.author,
  isbn: b.isbn ?? null,
  description: b.description ?? null,
  genreId: b.genreId ?? null,
  cover: b.cover ?? '',
  loanTo: b.loanTo ? toUser(b.loanTo) : null,
  isMarked: b.isMarked
})

export const fetchMe = (): Promise<User> => meApi.apiMeGet().then(toUser)

export const fetchFriends = (): Promise<User[]> =>
  friendsApi.apiFriendsGet().then((friends) => friends.map(toUser))

export const fetchGenres = (): Promise<Genre[]> =>
  genreApi.apiGenresGet().then((genres) => genres.map((g) => ({ id: g.genreId, name: g.name })))

export const fetchBooks = (usersById: Map<number, User>): Promise<Book[]> =>
  bookApi.apiBooksGet().then((books) => books.map((b) => toBook(b, usersById)))