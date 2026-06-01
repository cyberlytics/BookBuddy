import { watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { selectedFilterOptions, markedFilter } from './useSharedState'
import { activeOverlay } from './useOverlay'
import type { OverlayId } from './useOverlay'

const VALID_OVERLAYS: Exclude<OverlayId, null>[] = ['search', 'add', 'profil']

export function useUrlSync() {
  const route = useRoute()
  const router = useRouter()

  // ─── Filters ──────────────────────────────────────────────────────────────

  /** Filter params only — used when navigating between tabs so overlay isn't carried over */
  const toFilterQuery = (): Record<string, string> => {
    const q: Record<string, string> = {}
    if (selectedFilterOptions.value.length) q.owners = selectedFilterOptions.value.join(',')
    if (markedFilter.value) q.marked = '1'
    return q
  }

  const fromFilterQuery = (): void => {
    const raw = route.query.owners
    const nextOwners = raw ? String(raw).split(',').filter(Boolean) : []
    const nextMarked = route.query.marked === '1'
    if (JSON.stringify(nextOwners) !== JSON.stringify(selectedFilterOptions.value))
      selectedFilterOptions.value = nextOwners
    if (nextMarked !== markedFilter.value) markedFilter.value = nextMarked
  }

  // ─── Overlay ──────────────────────────────────────────────────────────────

  const fromOverlayQuery = (): void => {
    const raw = route.query.overlay as string
    const next = VALID_OVERLAYS.includes(raw as Exclude<OverlayId, null>)
      ? (raw as Exclude<OverlayId, null>)
      : null
    if (next !== activeOverlay.value) activeOverlay.value = next
  }

  /** Full query including overlay — used for replaceState syncs */
  const toFullQuery = (): Record<string, string> => {
    const q = toFilterQuery()
    if (activeOverlay.value) q.overlay = activeOverlay.value
    return q
  }

  // ─── Init + watchers ──────────────────────────────────────────────────────

  fromFilterQuery()
  fromOverlayQuery()

  // State to URL  (replace so filters/overlay don't pollute the history stack)
  watch(
    [selectedFilterOptions, markedFilter, activeOverlay],
    () => router.replace({ query: toFullQuery() }),
    { deep: true },
  )

  // URL to State  (back / forward navigation)
  watch(
    () => route.query,
    () => {
      fromFilterQuery()
      fromOverlayQuery()
    },
    { deep: true },
  )

  return { toFilterQuery }
}
