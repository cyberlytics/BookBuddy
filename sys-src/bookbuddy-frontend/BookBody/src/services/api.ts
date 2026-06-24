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

export const fetchMe = (): Promise<User> => meApi.apiMeGet().then(toUser)

export const fetchFriends = (): Promise<User[]> =>
  friendsApi.apiFriendsGet().then((friends) => friends.map(toUser))

export const fetchGenres = (): Promise<Genre[]> =>
  genreApi.apiGenresGet().then((genres) => genres.map((g) => ({ id: g.genreId, name: g.name })))

export const fetchBooks = (): Promise<Book[]> =>
  bookApi.apiBooksGet().then((books) => books.map(toBook))

export const fetchMeDelete = (): Promise<void> => meApi.apiMeDelete()

export const fetchAuthLogout = (): Promise<void> => authApi.apiAuthLogoutPost()

export const fetchMePatch = (password?: string | null, displayName?: string | null): Promise<void> =>
  meApi.apiMePatch({
    updateMeRequest: { password, displayName },
  })

export const fetchFriendsAdd = (username: string): Promise<void> => friendsApi.apiFriendsPost({addFriendRequest: {username}})

export const fetchFriendsIdDelete = (id: number): Promise<void> =>
  friendsApi.apiFriendsIdDelete({id})
