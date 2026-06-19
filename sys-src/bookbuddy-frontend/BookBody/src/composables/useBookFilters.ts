import { computed, ref, type Ref } from 'vue'
import type { Book, GroupedBooks, User } from '@/types'

export type BookFilterQuery = {
  owners?: string
  marked?: string
}

// Shared filter state
const selectedOwnerIds = ref<number[]>([])
const bookmarkedOnly = ref(false)

// Helpers
const userLabel = (user: User) => user.displayName || user.username

const sortIds = (ids: number[]) => [...ids].sort((a, b) => a - b)

const sameIds = (a: number[], b: number[]) =>
  a.length === b.length && a.every((id, index) => id === b[index])

const parseOwnerIds = (owners?: string) =>
  owners ? sortIds(owners.split(',').map(Number).filter(Number.isFinite)) : []

// Main filter composable
export function useBookFilters(users: Ref<User[]>) {
  // Filter options/state
  const ownerOptions = computed(() =>
      users.value?
    [...users.value].sort((a, b) => userLabel(a).localeCompare(userLabel(b)))
      :[],
  )

  const hasActiveFilters = computed(() => selectedOwnerIds.value.length > 0 || bookmarkedOnly.value)

  // Filter actions
  const toggleOwner = (id: number) => {
    const selected = selectedOwnerIds.value.includes(id)

    selectedOwnerIds.value = selected
      ? selectedOwnerIds.value.filter((ownerId) => ownerId !== id)
      : sortIds([...selectedOwnerIds.value, id])
  }

  const toggleBookmarkedOnly = () => {
    bookmarkedOnly.value = !bookmarkedOnly.value
  }

  const clearFilters = () => {
    selectedOwnerIds.value = []
    bookmarkedOnly.value = false
  }

  // Book filtering
  const matchesBook = (book: Book) => {
    const matchesOwner =
      selectedOwnerIds.value.length === 0 || selectedOwnerIds.value.includes(book.owner.id)

    const matchesBookmark = !bookmarkedOnly.value || book.isBookmarked

    return matchesOwner && matchesBookmark
  }

  // URL sync
  const toFilterQuery = (): BookFilterQuery => {
    const query: BookFilterQuery = {}

    if (selectedOwnerIds.value.length) {
      query.owners = selectedOwnerIds.value.join(',')
    }

    if (bookmarkedOnly.value) {
      query.marked = '1'
    }

    return query
  }

  const readFilterQuery = (query: BookFilterQuery) => {
    const ownerIds = parseOwnerIds(query.owners)

    if (!sameIds(ownerIds, selectedOwnerIds.value)) {
      selectedOwnerIds.value = ownerIds
    }

    bookmarkedOnly.value = query.marked === '1'
  }

  return {
    selectedOwnerIds,
    bookmarkedOnly,

    ownerOptions,
    hasActiveFilters,

    toggleOwner,
    toggleBookmarkedOnly,
    clearFilters,

    matchesBook,

    toFilterQuery,
    readFilterQuery,
  }
}

// Convenience composable for views
export function useFilteredGenres(
  source: Ref<GroupedBooks[]>,
  users: Ref<User[]>,
  predicate?: (book: Book) => boolean,
) {
  const { matchesBook } = useBookFilters(users)

  const visibleGenres = computed(() =>
    source.value
      .map((genre) => ({
        ...genre,
        books: genre.books.filter(
          (book) => matchesBook(book) && (predicate ? predicate(book) : true),
        ),
      }))
      .filter((genre) => genre.books.length > 0),
  )
  const hasVisibleBooks = computed(() => visibleGenres.value.length > 0)

  return {
    visibleGenres,
    hasVisibleBooks,
  }
}
