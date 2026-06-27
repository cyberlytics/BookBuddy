import { computed, type Ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { activeOverlay, type OverlayName } from './useOverlay'
import { useBookFilters, type BookFilterQuery } from './useBookFilters'
import type { User } from '@/types'


type UrlQuery = BookFilterQuery & {
  overlay?: OverlayName
}

const VALID_OVERLAYS = ['search', 'add', 'profil', 'book'] as const

export const ownerFiltersAllowed = (path: string) => path === '/' || path === '/borrowed'

// Helpers
const isValidOverlay = (value: unknown): value is OverlayName =>
  typeof value === 'string' && VALID_OVERLAYS.includes(value as OverlayName)

const queriesEqual = (current: Record<string, unknown>, next: UrlQuery) => {
  const keys = new Set([...Object.keys(current), ...Object.keys(next)])

  return [...keys].every((key) => current[key] === next[key as keyof UrlQuery])
}

// Main URL sync composable
export function useUrlSync(users: Ref<User[]>) {
  const route = useRoute()
  const router = useRouter()

  const { selectedOwnerIds, bookmarkedOnly, toFilterQuery, readFilterQuery } = useBookFilters(users)

  const showOwnerFilters = computed(() => ownerFiltersAllowed(route.path))

  // Query building
  const buildQuery = (): UrlQuery => {
    const query: UrlQuery = toFilterQuery()

    if (!showOwnerFilters.value) {
      delete query.owners
    }

    if (activeOverlay.value) {
      query.overlay = activeOverlay.value
    }

    return query
  }

  // Query reading
  const readQuery = () => {
    const query = route.query as UrlQuery

    readFilterQuery({
      owners: showOwnerFilters.value ? query.owners : undefined,
      marked: query.marked,
    })

    activeOverlay.value = isValidOverlay(query.overlay) ? query.overlay : null
  }

  // Query writing
  const writeQuery = () => {
    const query = buildQuery()

    if (queriesEqual(route.query, query)) return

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
    showOwnerFilters,
  }
}
