import { ref, nextTick, watch, onMounted, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import { categories } from '@/data/books'
import { selectedFilterOptions, markedFilter } from './useSharedState'

export function useMobileLayout() {
  const route = useRoute()

  const activeCategory = ref(categories[0].id)
  const layoutOpen = ref(false)
  const isMobile = ref(false)
  const mobileBarVisible = ref(true)
  const ready = ref(false)
  const mobileBarHeight = ref(0)

  let lastScrollY = 0
  let forceBarUntil = 0
  let ticking = false
  let mql: MediaQueryList
  let mobileBarObserver: ResizeObserver | null = null

  // ─── CSS-var helpers ────────────────────────────────────────────────────────

  const cssContentGap = (): number =>
    parseFloat(
      getComputedStyle(document.documentElement).getPropertyValue('--mobile-content-gap'),
    ) || 0

  const setBarVar = (h: number): void => {
    mobileBarHeight.value = h
    document.documentElement.style.setProperty('--mobile-bar-h', h + 'px')
  }

  const measureBar = (): number => {
    if (!isMobile.value || !layoutOpen.value) return 0
    const el = document.querySelector<HTMLElement>('.mobile-controls')
    return el ? Math.ceil(el.getBoundingClientRect().height) : 0
  }

  const syncBarHeight = (): void =>
    nextTick(() => requestAnimationFrame(() => setBarVar(measureBar())))

  const getBarHeight = (): number =>
    isMobile.value && layoutOpen.value ? mobileBarHeight.value || measureBar() : 0

  // ─── Mobile bar show / hide on scroll ──────────────────────────────────────

  const showBar = (holdMs = 0): void => {
    mobileBarVisible.value = true
    if (holdMs) forceBarUntil = Date.now() + holdMs
  }

  const tickBar = (): void => {
    ticking = false
    if (!isMobile.value || !layoutOpen.value) {
      lastScrollY = window.scrollY
      return
    }
    const y = window.scrollY
    const delta = y - lastScrollY
    if (delta > 10 && y > getBarHeight() + 18) {
      mobileBarVisible.value = false
      forceBarUntil = 0
    } else if (y <= 4 || Date.now() < forceBarUntil || delta < -2) {
      mobileBarVisible.value = true
    }
    lastScrollY = y
  }

  // ─── Active-category detection ─────────────────────────────────────────────────

  const setActive = (): void => {
    if (isMobile.value && !layoutOpen.value) return
    const sections = [...document.querySelectorAll<HTMLElement>('.section')]
    if (!sections.length) {
      if (selectedFilterOptions.value.length) activeCategory.value = ''
      return
    }
    const probeY =
      window.scrollY + (isMobile.value ? getBarHeight() + 90 : window.innerHeight * 0.34)
    let current = sections[0].id
    sections.forEach((s) => {
      if (s.offsetTop <= probeY) current = s.id
    })
    activeCategory.value = current
  }

  // ─── Category scroll / open / close ───────────────────────────────────────────

  const scrollToCategory = (id: string, behavior: ScrollBehavior = 'smooth'): void => {
    const el = document.getElementById(id)
    if (!el) return
    const offset = isMobile.value ? getBarHeight() + cssContentGap() : 0
    window.scrollTo({
      top: Math.max(0, el.getBoundingClientRect().top + window.scrollY - offset),
      behavior,
    })
  }

  const openBooks = (id: string, behavior: ScrollBehavior = 'smooth'): void => {
    const wasOpen = layoutOpen.value
    activeCategory.value = id
    layoutOpen.value = true
    showBar(900)
    nextTick(() => {
      syncBarHeight()
      window.setTimeout(
        () => {
          syncBarHeight()
          showBar(900)
          scrollToCategory(id, behavior)
          lastScrollY = window.scrollY
          window.setTimeout(
            () => {
              showBar(350)
              syncBarHeight()
              setActive()
              lastScrollY = window.scrollY
            },
            behavior === 'smooth' ? 520 : 50,
          )
        },
        wasOpen ? 30 : 70,
      )
    })
  }

  const closeBooks = (pushState = true): void => {
    layoutOpen.value = false
    mobileBarVisible.value = true
    forceBarUntil = 0
    setBarVar(0)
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
    if (categories.some((g) => g.id === hash)) {
      openBooks(hash, 'auto')
    } else {
      layoutOpen.value = false
      mobileBarVisible.value = true
      forceBarUntil = 0
      setBarVar(0)
    }
  }

  // ─── Scroll + resize handlers ───────────────────────────────────────────────

  const onScroll = (): void => {
    setActive()
    if (!ticking) {
      ticking = true
      requestAnimationFrame(tickBar)
    }
  }

  const onResize = (): void => {
    const next = mql.matches
    const changed = next !== isMobile.value
    isMobile.value = next
    syncBarHeight()
    if (changed) {
      if (!isMobile.value) {
        layoutOpen.value = false
        mobileBarVisible.value = true
        forceBarUntil = 0
        setBarVar(0)
      } else {
        handleRoute()
      }
    }
    setActive()
  }

  // ─── Watchers ───────────────────────────────────────────────────────────────

  // Re-check active category + bar height whenever filters change
  watch(
    [selectedFilterOptions, markedFilter],
    () =>
      nextTick(() => {
        syncBarHeight()
        setActive()
      }),
    { deep: true },
  )
  // Re-measure bar on any layout-state change
  watch([layoutOpen, mobileBarVisible, isMobile], syncBarHeight)
  // Re-measure after the filter-bar collapse animation (0.22 s) finishes on route change
  watch(
    () => route.path,
    () => window.setTimeout(syncBarHeight, 260),
  )

  // ─── Lifecycle ──────────────────────────────────────────────────────────────

  onMounted(() => {
    mql = window.matchMedia('(max-width:799px)')
    isMobile.value = mql.matches
    lastScrollY = window.scrollY

    window.addEventListener('scroll', onScroll, { passive: true })
    window.addEventListener('resize', onResize)
    window.addEventListener('popstate', handleRoute)

    handleRoute()

    nextTick(() => {
      const el = document.querySelector('.mobile-controls')
      if (el && typeof ResizeObserver !== 'undefined') {
        mobileBarObserver = new ResizeObserver(syncBarHeight)
        mobileBarObserver.observe(el)
      }
      syncBarHeight()
    })

    if (!isMobile.value && location.hash)
      nextTick(() => document.querySelector(location.hash)?.scrollIntoView())

    // Two rAFs so the first paint is done before we mark ready (prevents
    // layout transition flicker on initial load)
    requestAnimationFrame(() =>
      requestAnimationFrame(() => {
        ready.value = true
        syncBarHeight()
      }),
    )
  })

  onBeforeUnmount(() => {
    window.removeEventListener('scroll', onScroll)
    window.removeEventListener('resize', onResize)
    window.removeEventListener('popstate', handleRoute)
    mobileBarObserver?.disconnect()
  })

  return {
    activeCategory,
    layoutOpen,
    isMobile,
    mobileBarVisible,
    ready,
    closeBooks,
    onCategoryClick,
  }
}
