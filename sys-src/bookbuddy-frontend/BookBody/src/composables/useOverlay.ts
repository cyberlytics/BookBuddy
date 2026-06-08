import { ref } from 'vue'

export type OverlayName = 'search' | 'profil' | 'add'
export type OverlayId = OverlayName | null

// Shared overlay state
export const activeOverlay = ref<OverlayId>(null)

// Overlay actions
export const openOverlay = (name: OverlayName) => {
  activeOverlay.value = name
}

export const closeOverlay = () => {
  activeOverlay.value = null
}