import { computed, ref } from 'vue'
import type { Book, Genre, GroupedBooks } from '@/types'
import { books as seedBooks, genres } from '@/data/books'

// Fallback genre for books without a valid genre
const UNCATEGORIZED: Genre = { id: 0, name: 'Sonstige' }

// Shared book state
const books = ref<Book[]>(seedBooks.map((book) => ({ ...book })))

// Helpers
const hasGenre = (book: Book, genre: Genre) => book.genreId === genre.id

const hasKnownGenre = (book: Book, genreIds: Set<number>) =>
  book.genreId != null && genreIds.has(book.genreId)

const onlyWithBooks = (genre: GroupedBooks) => genre.books.length > 0

const toNavGenre = (genre: GroupedBooks): Genre => ({
  id: genre.id,
  name: genre.name,
})

// Grouped book data
const genresWithBooks = computed<GroupedBooks[]>(() => {
  const genreIds = new Set(genres.map((genre) => genre.id))

  const grouped = genres.map((genre) => ({
    ...genre,
    books: books.value.filter((book) => hasGenre(book, genre)),
  }))

  const uncategorizedBooks = books.value.filter((book) => !hasKnownGenre(book, genreIds))

  if (uncategorizedBooks.length) {
    grouped.push({
      ...UNCATEGORIZED,
      books: uncategorizedBooks,
    })
  }

  return grouped
})

// Genres used in the side navigation
const navGenres = computed<Genre[]>(() => genresWithBooks.value.map(toNavGenre))

// Applies a book predicate while keeping the genre structure
const filterGenres = (predicate: (book: Book) => boolean): GroupedBooks[] =>
  genresWithBooks.value
    .map((genre) => ({
      ...genre,
      books: genre.books.filter(predicate),
    }))
    .filter(onlyWithBooks)

// Book actions
const toggleBookmark = (book: Book) => {
  book.isBookmarked = !book.isBookmarked
}

// Main books composable
export function useBooks() {
  return {
    books,
    genresWithBooks,
    navGenres,
    filterGenres,
    toggleBookmark,
  }
}
