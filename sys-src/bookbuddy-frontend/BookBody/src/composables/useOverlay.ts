import { ref } from 'vue'
import type { Book } from '@/types'

export type OverlayName = 'search' | 'profil' | 'add' | 'book'
export type OverlayId = OverlayName | null

// Shared overlay state
export const activeOverlay = ref<OverlayId>(null)
export const overlayBook = ref<Book>()

// Overlay actions
export const openOverlay = (name: OverlayName) => {
  activeOverlay.value = name
}

export const openBookOverlay = (book: Book) => {
  activeOverlay.value = 'book'
  overlayBook.value = book
}

export const closeOverlay = () => {
  activeOverlay.value = null
}
