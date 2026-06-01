import { ref, watch, nextTick, onMounted, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import { categories } from '@/data/books'
import { selectedFilterOptions, markedFilter } from './useSharedState'
import { useMobileBar } from './useMobileBar'
import { useScrollTracker } from './useScrollTracker'


export function useLayoutOrchestrator() {
  const route = useRoute()
  const layoutOpen = ref(false)
  const ready = ref(false)
  const isMobile = ref(false)

  let mql: MediaQueryList | null = null
  const onBreakpoint = (e: MediaQueryListEvent): void => {
    isMobile.value = e.matches
  }

  const bar = useMobileBar(isMobile, layoutOpen)
  const { activeCategory, setActive } = useScrollTracker(isMobile, layoutOpen, bar.getBarHeight)

  // ─── Reset / scroll / open / close ──────────────────────────────────────────

  const resetLayout = (): void => {
    layoutOpen.value = false
    bar.reset()
  }

  const scrollToCategory = (id: string, behavior: ScrollBehavior = 'smooth'): void => {
    const el = document.getElementById(id)
    if (!el) return
    const offset = isMobile.value ? bar.getBarHeight() + bar.cssContentGap() : 0
    window.scrollTo({
      top: Math.max(0, el.getBoundingClientRect().top + window.scrollY - offset),
      behavior,
    })
  }

  const openBooks = (id: string, behavior: ScrollBehavior = 'smooth'): void => {
    const wasOpen = layoutOpen.value
    activeCategory.value = id
    layoutOpen.value = true
    bar.showBar(900)
    nextTick(() => {
      bar.syncBarHeight()
      window.setTimeout(
        () => {
          bar.syncBarHeight()
          bar.showBar(900)
          scrollToCategory(id, behavior)
          bar.resetScrollAnchor()
          window.setTimeout(
            () => {
              bar.showBar(350)
              bar.syncBarHeight()
              setActive()
              bar.resetScrollAnchor()
            },
            behavior === 'smooth' ? 520 : 50,
          )
        },
        wasOpen ? 30 : 70,
      )
    })
  }

  const closeBooks = (pushState = true): void => {
    resetLayout()
    // Remove the category hash but keep query params (filter state)
    if (pushState) history.pushState(null, '', location.pathname + location.search)
    nextTick(() => window.scrollTo({ top: 0, behavior: 'smooth' }))
  }

  const onCategoryClick = (e: Event, id: string): void => {
    if (!isMobile.value) {
      window.setTimeout(setActive, 350)
      return
    }
    e.preventDefault()
    // Push category hash while preserving any filter query params
    if (location.hash !== '#' + id)
      history.pushState(null, '', location.pathname + location.search + '#' + id)
    openBooks(id)
  }

  // ─── Hash / popstate routing ────────────────────────────────────────────────

  const handleRoute = (): void => {
    if (!isMobile.value) {
      setActive()
      return
    }
    const hash = location.hash.slice(1)
    if (categories.some((g) => g.id === hash)) openBooks(hash, 'auto')
    else resetLayout()
  }

  // ─── Watchers ───────────────────────────────────────────────────────────────

  // Filters changed → re-measure bar + re-check active category
  watch(
    [selectedFilterOptions, markedFilter],
    () =>
      nextTick(() => {
        bar.syncBarHeight()
        if (isMobile.value && layoutOpen.value) {
          window.scrollTo({ top: 0, behavior: 'smooth' })
        }
        setActive()
      }),
    { deep: true },
  )
  // Re-measure after the filter-bar collapse animation (0.22 s) finishes on route change
  watch(
    () => route.path,
    () => window.setTimeout(bar.syncBarHeight, 260),
  )
  // Crossing the breakpoint → collapse (to desktop) or re-resolve the hash (to mobile)
  watch(isMobile, () => {
    if (!isMobile.value) resetLayout()
    else handleRoute()
  })

  // ─── Lifecycle ──────────────────────────────────────────────────────────────

  onMounted(() => {
    // Breakpoint is read from CSS so the JS follows the declared value.
    // NOTE: a CSS @media query can't read a custom property, so --mobile-bp and
    // the @media (max-width:799px) rule in main.css MUST be kept in sync.
    const bp =
      getComputedStyle(document.documentElement).getPropertyValue('--mobile-bp').trim() || '799px'
    mql = window.matchMedia(`(max-width:${bp})`)
    isMobile.value = mql.matches
    mql.addEventListener('change', onBreakpoint)

    bar.resetScrollAnchor()
    window.addEventListener('popstate', handleRoute)
    handleRoute()

    if (!isMobile.value && location.hash)
      nextTick(() => document.querySelector(location.hash)?.scrollIntoView())

    // Two rAFs so the first paint is done before we mark ready (prevents
    // layout transition flicker on initial load)
    requestAnimationFrame(() =>
      requestAnimationFrame(() => {
        ready.value = true
        bar.syncBarHeight()
      }),
    )
  })

  onBeforeUnmount(() => {
    mql?.removeEventListener('change', onBreakpoint)
    window.removeEventListener('popstate', handleRoute)
  })

  return {
    activeCategory,
    layoutOpen,
    isMobile,
    mobileBarVisible: bar.mobileBarVisible,
    ready,
    closeBooks,
    onCategoryClick,
  }
}