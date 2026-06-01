import { ref } from 'vue'

export type OverlayId = 'search' | 'profil' | 'add' | null

export const activeOverlay = ref<OverlayId>(null)
export const openOverlay = (id: Exclude<OverlayId, null>) => {
  activeOverlay.value = id
}
export const closeOverlay = () => {
  activeOverlay.value = null
}