import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import type { Genre, Book, GroupedBooks, User } from '@/types'
import { fetchBooks, fetchGenres } from '@/services/api'
import { useUserStore } from '@/stores/user'

// Fallback genre for books without a valid genre
const UNCATEGORIZED: Genre = { id: 0, name: 'Sonstige' }

export const useBookStore = defineStore('book', () => {
  const books = ref<Book[]>([])
  const genres = ref<Genre[]>([])

  const loaded = ref(false)
  let inFlight: Promise<void> | null = null

  // Grouped book data
  const genresWithBooks = computed<GroupedBooks[]>(() => {
    const genreIds = new Set(genres.value.map((genre) => genre.id))

    const grouped = genres.value.map((genre) => ({
      ...genre,
      books: books.value.filter((book) => book.genreId === genre.id),
    }))

    const uncategorizedBooks = books.value.filter((book) => !(book.genreId != null && genreIds.has(book.genreId)))

    if (uncategorizedBooks.length) {
      grouped.push({
        ...UNCATEGORIZED,
        books: uncategorizedBooks,
      })
    }

    return grouped
  })
  // Genres used in the side navigation
  const navGenres = computed<Genre[]>(() => genresWithBooks.value.map((genre: GroupedBooks): Genre => ({
    id: genre.id,
    name: genre.name,
  })))

  async function reloadBooks() {
    const userStore = useUserStore()

    try {
      // Resolved owners against the known users (current user + friends)
      await userStore.loadUsers()
      const usersById = new Map<number, User>(userStore.users.map((user) => [user.id, user]))

      const [genreList, bookList] = await Promise.all([fetchGenres(), fetchBooks(usersById)])
      genres.value = genreList
      books.value = bookList
      loaded.value = true
    } catch (error) {
      console.error(error)
    }
  }

  function loadBooks() {
    if (loaded.value) return Promise.resolve()

    if (!inFlight) {
      inFlight = reloadBooks().finally(() => {
        inFlight = null
      })
    }

    return inFlight
  }

  return { books, genres, genresWithBooks, navGenres, loadBooks, reloadBooks }
})
