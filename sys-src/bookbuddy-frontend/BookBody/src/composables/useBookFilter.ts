import type { Book } from '@/types'
import { markedIsbns } from '@/data/books'
import { selectedFilterOptions, markedFilter } from './useSharedState'

export function bookMatchesFilters(book: Book, ignoreOwnerFilter = false): boolean {
  const ownerOk =
    ignoreOwnerFilter ||
    selectedFilterOptions.value.length === 0 ||
    selectedFilterOptions.value.includes(book.owner)
  const markedOk = !markedFilter.value || markedIsbns.value.has(book.isbn)
  return ownerOk && markedOk
}