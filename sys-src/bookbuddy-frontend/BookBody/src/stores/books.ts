import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { BookApi, type Book as BookGenerated } from '@/generated-api'
import type { Genre, Book, GroupedBooks } from '@/types'

// Fallback genre for books without a valid genre
const UNCATEGORIZED: Genre = { id: 0, name: 'Sonstige' }

export const useBookStore = defineStore('book', () => {
  const books = ref<Book[]>([])
  const genres = ref<Genre[]>([])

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
    const api = new BookApi()

    //TODO: Genres laden, wenn Api umgesetzt
    genres.value = [
      { id: 1, name: 'Unterhaltung' },
      { id: 2, name: 'Wissen' },
      { id: 3, name: 'Lernen' },
      { id: 4, name: 'Kinder' },
      { id: 5, name: 'Comics' },
      { id: 6, name: 'Freizeit' },
      { id: 7, name: 'Reise & Sprache' },
    ]

    try {
      //TODO: Load books, wenn Api angepasst an Buchformat
      //const sourceBooks = await api.booksGet()
      //TODO: Prüfen ob richtig gemappt wird -> was anderes aus dem Backend bekommen!
      //books.value = sourceBooks as BookGenerated as Book[]
      books.value = bookTest
      console.log(books.value)
    } catch (error) {
      console.error(error)
    }
  }

  async function loadBooks() {
    if (books.value.length < 1 || genres.value.length < 1) {
      await reloadBooks()
    }
  }

  return { books, genres, genresWithBooks, navGenres, loadBooks, reloadBooks }
})


const bookTest: Book[] = [
  {
    id: 1,
    title: "Harry Potter and the Philosopher's Stone",
    cover: 'https://covers.openlibrary.org/b/isbn/9780439708180-L.jpg',
    genreId: 1,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: true,
  },
  {
    id: 2,
    title: 'The Girl with the Dragon Tattoo',
    cover: 'https://covers.openlibrary.org/b/isbn/9781847245458-L.jpg',
    genreId: 1,
    owner:  { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 3,
    title: "The Hitchhiker's Guide to the Galaxy",
    cover: 'https://covers.openlibrary.org/b/isbn/9780345391803-L.jpg',
    genreId: 1,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 4,
    title: 'Gone Girl',
    cover: 'https://covers.openlibrary.org/b/isbn/9780307588364-L.jpg',
    genreId: 1,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 5,
    title: 'The Name of the Wind',
    cover: 'https://covers.openlibrary.org/b/isbn/9780756404741-L.jpg',
    genreId: 1,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 6,
    title: 'The Hunger Games',
    cover: 'https://covers.openlibrary.org/b/isbn/9780439023481-L.jpg',
    genreId: 1,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 7,
    title: 'Sapiens',
    cover: 'https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg',
    genreId: 2,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    isBookmarked: true,
  },
  {
    id: 8,
    title: 'Atomic Habits',
    cover: 'https://covers.openlibrary.org/b/isbn/9780735211292-L.jpg',
    genreId: 2,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 9,
    title: 'Thinking, Fast and Slow',
    cover: 'https://covers.openlibrary.org/b/isbn/9780374533557-L.jpg',
    genreId: 2,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    isBookmarked: false,
  },
  {
    id: 10,
    title: 'Becoming',
    cover: 'https://covers.openlibrary.org/b/isbn/9781524763138-L.jpg',
    genreId: 2,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 11,
    title: 'Educated',
    cover: 'https://covers.openlibrary.org/b/isbn/9780399590504-L.jpg',
    genreId: 2,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 12,
    title: 'The Body Keeps the Score',
    cover: 'https://covers.openlibrary.org/b/isbn/9780143127741-L.jpg',
    genreId: 2,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 13,
    title: 'Clean Code',
    cover: 'https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg',
    genreId: 3,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: true,
  },
  {
    id: 14,
    title: 'The Pragmatic Programmer',
    cover: 'https://covers.openlibrary.org/b/isbn/9780135957059-L.jpg',
    genreId: 3,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 15,
    title: 'Deep Work',
    cover: 'https://covers.openlibrary.org/b/isbn/9781455586691-L.jpg',
    genreId: 3,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 16,
    title: 'Make It Stick',
    cover: 'https://covers.openlibrary.org/b/isbn/9780674729018-L.jpg',
    genreId: 3,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 17,
    title: 'A Mind for Numbers',
    cover: 'https://covers.openlibrary.org/b/isbn/9780399165245-L.jpg',
    genreId: 3,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 18,
    title: 'The Little Prince',
    cover: 'https://covers.openlibrary.org/b/isbn/9780156012195-L.jpg',
    genreId: 4,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 19,
    title: "Charlotte's Web",
    cover: 'https://covers.openlibrary.org/b/isbn/9780061124952-L.jpg',
    genreId: 4,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 20,
    title: 'Matilda',
    cover: 'https://covers.openlibrary.org/b/isbn/9780142410370-L.jpg',
    genreId: 4,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 21,
    title: 'Where the Wild Things Are',
    cover: 'https://covers.openlibrary.org/b/isbn/9780064431781-L.jpg',
    genreId: 4,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 22,
    title: 'Persepolis',
    cover: 'https://covers.openlibrary.org/b/isbn/9780375422300-L.jpg',
    genreId: 5,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: true,
  },
  {
    id: 23,
    title: 'Maus',
    cover: 'https://covers.openlibrary.org/b/isbn/9780679748403-L.jpg',
    genreId: 5,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 24,
    title: 'Watchmen',
    cover: 'https://covers.openlibrary.org/b/isbn/9780930289232-L.jpg',
    genreId: 5,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 25,
    title: 'One Piece, Vol. 1',
    cover: 'https://covers.openlibrary.org/b/isbn/9781569319017-L.jpg',
    genreId: 5,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 26,
    title: 'Salt, Fat, Acid, Heat',
    cover: 'https://covers.openlibrary.org/b/isbn/9781476753836-L.jpg',
    genreId: 6,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 27,
    title: 'The Joy of Cooking',
    cover: 'https://covers.openlibrary.org/b/isbn/9780743246262-L.jpg',
    genreId: 6,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 28,
    title: 'Ikigai',
    cover: 'https://covers.openlibrary.org/b/isbn/9780143130727-L.jpg',
    genreId: 6,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 29,
    title: 'The Life-Changing Magic of Tidying Up',
    cover: 'https://covers.openlibrary.org/b/isbn/9781607747307-L.jpg',
    genreId: 6,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 30,
    title: 'Into the Wild',
    cover: 'https://covers.openlibrary.org/b/isbn/9780385486804-L.jpg',
    genreId: 7,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: true,
  },
  {
    id: 31,
    title: 'A Year in Provence',
    cover: 'https://covers.openlibrary.org/b/isbn/9780679731146-L.jpg',
    genreId: 7,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 32,
    title: 'Eat Pray Love',
    cover: 'https://covers.openlibrary.org/b/isbn/9780143038412-L.jpg',
    genreId: 7,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 33,
    title: 'The Art of War',
    cover: 'https://covers.openlibrary.org/b/isbn/9781599869773-L.jpg',
    genreId: null,
    owner: { id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 34,
    title: 'Meditations',
    cover: 'https://covers.openlibrary.org/b/isbn/9780140449334-L.jpg',
    genreId: null,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 35,
    title: "Man's Search for Meaning",
    cover: 'https://covers.openlibrary.org/b/isbn/9780807014271-L.jpg',
    genreId: null,
    owner: { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
    loanedTo: null,
    isBookmarked: false,
  },
  {
    id: 36,
    title: 'Sapiens',
    cover: 'https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg',
    genreId: 2,
    owner: { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
    loanedTo: null,
    isBookmarked: false,
  },
]
