import { watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { activeOverlay } from './useOverlay'
import { useBookFilters, type BookFilterQuery } from './useBookFilters'
import type { OverlayName } from './useOverlay'

type UrlQuery = BookFilterQuery & {
  overlay?: OverlayName
}

const VALID_OVERLAYS: OverlayName[] = ['search', 'add', 'profil']

// Helpers
const sameQuery = (current: Record<string, unknown>, next: UrlQuery) => {
  const keys = new Set([...Object.keys(current), ...Object.keys(next)])

  for (const key of keys) {
    if (current[key] !== next[key as keyof UrlQuery]) {
      return false
    }
  }

  return true
}
const isValidOverlay = (value: unknown): value is OverlayName =>
  VALID_OVERLAYS.includes(value as OverlayName)
const ownerFiltersAllowed = (path: string) => path === '/'

// Main URL sync composable
export function useUrlSync() {
  const route = useRoute()
  const router = useRouter()

  const { selectedOwnerIds, bookmarkedOnly, toFilterQuery, readFilterQuery } = useBookFilters()

  // Query building
  const buildQuery = (): UrlQuery => {
    const query: UrlQuery = toFilterQuery()

    if (!ownerFiltersAllowed(route.path)) {
      delete query.owners
    }

    if (activeOverlay.value) {
      query.overlay = activeOverlay.value
    }

    return query
  }

  // Query reading
  const readOverlayQuery = () => {
    const overlay = route.query.overlay

    activeOverlay.value = isValidOverlay(overlay) ? overlay : null
  }

  const readFilterQueryForRoute = () => {
    const query = route.query as BookFilterQuery

    readFilterQuery({
      ...query,
      owners: ownerFiltersAllowed(route.path) ? query.owners : undefined,
    })
  }

  const readQuery = () => {
    readFilterQueryForRoute()
    readOverlayQuery()
  }

  // Query writing
  const writeQuery = () => {
    const query = buildQuery()

    if (sameQuery(route.query, query)) return

    router.replace({
      query,
      hash: route.hash,
    })
  }

  // Initial sync
  readQuery()
  writeQuery()

  // Watchers
  watch([selectedOwnerIds, bookmarkedOnly, activeOverlay], writeQuery, { deep: true })

  watch(
    () => [route.path, route.query],
    () => {
      readQuery()
      writeQuery()
    },
    { deep: true },
  )

  return {
    toFilterQuery,
  }
}
