import { ref, watch, nextTick, onMounted, onBeforeUnmount, type Ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useBookFilters } from './useBookFilters'
import { useMobileBar } from './useMobileBar'
import { useScrollTracker } from './useScrollTracker'
import type { Genre, User } from '@/types'

const BAR_HOLD_LONG = 900
const BAR_HOLD_SHORT = 350

const OPEN_DELAY = 70
const REOPEN_DELAY = 30

const SMOOTH_SCROLL_DONE = 520
const AUTO_SCROLL_DONE = 50

export function useLayoutOrchestrator(navGenres: Ref<Genre[]>, users: Ref<User[]>) {
  const route = useRoute()
  const router = useRouter()

  // Layout state
  const bookListOpen = ref(false)
  const ready = ref(false)
  const isMobile = ref(false)

  // Other composables
  const bar = useMobileBar(isMobile, bookListOpen)
  const { activeCategory, setActive } = useScrollTracker(isMobile, bookListOpen, bar.getBarHeight)
  const { selectedOwnerIds, bookmarkedOnly } = useBookFilters(users)

  let mediaQuery: MediaQueryList | null = null

  const onMediaChange = (e: MediaQueryListEvent) => {
    isMobile.value = e.matches
  }

  // Helpers
  const pushHash = (hash: string) => {
    router.push({
      path: route.path,
      query: route.query,
      hash,
    })
  }

  const getMobileBreakpoint = () =>
    getComputedStyle(document.documentElement).getPropertyValue('--mobile-bp').trim() || '799px'

  const getGenreIdFromHash = () => {
    const value = route.hash.slice(1)
    if (!value) return null

    const id = Number(value)
    const exists = navGenres.value.some((genre: Genre) => genre.id === id)

    return exists ? id : null
  }

  const resetLayout = () => {
    bookListOpen.value = false
    bar.reset()
  }

  const showMeasuredBar = (holdMs: number) => {
    bar.syncBarHeight()
    bar.showBar(holdMs)
  }

  const scrollToCategory = (id: number, behavior: ScrollBehavior = 'smooth') => {
    const el = document.getElementById(String(id))
    if (!el) return

    const offset = isMobile.value ? bar.getBarHeight() + bar.cssContentGap() : 0

    window.scrollTo({
      top: Math.max(0, el.getBoundingClientRect().top + window.scrollY - offset),
      behavior,
    })
  }

  // Opening/closing mobile book list
  const finishOpenBookList = (id: number, behavior: ScrollBehavior) => {
    showMeasuredBar(BAR_HOLD_LONG)
    scrollToCategory(id, behavior)
    bar.resetScrollAnchor()

    window.setTimeout(
      () => {
        showMeasuredBar(BAR_HOLD_SHORT)
        setActive()
        bar.resetScrollAnchor()
      },
      behavior === 'smooth' ? SMOOTH_SCROLL_DONE : AUTO_SCROLL_DONE,
    )
  }

  const openBookList = (id: number, behavior: ScrollBehavior = 'smooth') => {
    const delay = bookListOpen.value ? REOPEN_DELAY : OPEN_DELAY

    activeCategory.value = id
    bookListOpen.value = true
    bar.showBar(BAR_HOLD_LONG)

    nextTick(() => {
      bar.syncBarHeight()
      window.setTimeout(() => finishOpenBookList(id, behavior), delay)
    })
  }

  const closeBookList = () => {
    resetLayout()

    if (route.hash) {
      pushHash('')
    }

    nextTick(() => {
      window.scrollTo({ top: 0, behavior: 'smooth' })
    })
  }

  // Category navigation
  const onCategoryClick = (e: Event, id: number) => {
    if (!isMobile.value) {
      window.setTimeout(setActive, 350)
      return
    }

    e.preventDefault()

    if (route.hash === `#${id}`) {
      openBookList(id)
    } else {
      pushHash(`#${id}`)
    }
  }

  // Route/hash handling
  const handleRoute = () => {
    if (!isMobile.value) {
      nextTick(setActive)
      return
    }

    const genreId = getGenreIdFromHash()

    if (genreId) {
      openBookList(genreId, 'auto')
    } else {
      resetLayout()
    }
  }

  // Watchers
  watch(
    [selectedOwnerIds, bookmarkedOnly],
    () => {
      nextTick(() => {
        bar.syncBarHeight()

        if (isMobile.value && bookListOpen.value) {
          window.scrollTo({ top: 0, behavior: 'smooth' })
        }

        setActive()
      })
    },
    { deep: true },
  )

  watch(
    () => [route.path, route.hash],
    () => {
      handleRoute()
      window.setTimeout(bar.syncBarHeight, 260)
    },
  )

  watch(isMobile, handleRoute)

  watch(
    () => navGenres.value.length,
    (count) => {
      if (count > 0) nextTick(setActive)
    },
  )

  // Lifecycle
  onMounted(() => {
    mediaQuery = window.matchMedia(`(max-width:${getMobileBreakpoint()})`)
    isMobile.value = mediaQuery.matches

    mediaQuery.addEventListener('change', onMediaChange)

    bar.resetScrollAnchor()
    handleRoute()

    if (!isMobile.value && route.hash) {
      nextTick(() => document.querySelector(route.hash)?.scrollIntoView())
    }

    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        ready.value = true
        bar.syncBarHeight()
      })
    })
  })

  onBeforeUnmount(() => {
    mediaQuery?.removeEventListener('change', onMediaChange)
  })

  return {
    activeCategory,
    bookListOpen,
    isMobile,
    mobileBarVisible: bar.mobileBarVisible,
    ready,
    closeBookList,
    onCategoryClick,
  }
}
