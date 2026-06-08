import { ref, nextTick, watch, onMounted, onBeforeUnmount, type Ref } from 'vue'

const MOBILE_CONTROLS_SELECTOR = '.mobile-controls'

const HIDE_SCROLL_DELTA = 10
const SHOW_SCROLL_DELTA = -2
const TOP_VISIBLE_Y = 4
const HIDE_AFTER_BAR_OFFSET = 18

export function useMobileBar(isMobile: Ref<boolean>, bookListOpen: Ref<boolean>) {
  // State
  const mobileBarVisible = ref(true)
  const mobileBarHeight = ref(0)

  let lastScrollY = 0
  let forceBarUntil = 0
  let ticking = false
  let resizeObserver: ResizeObserver | null = null

  // Helpers
  const getControlsEl = () => document.querySelector<HTMLElement>(MOBILE_CONTROLS_SELECTOR)

  const cssContentGap = () =>
    parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--mobile-content-gap')) ||
    0

  const setBarHeight = (height: number) => {
    mobileBarHeight.value = height
    document.documentElement.style.setProperty('--mobile-bar-h', `${height}px`)
  }

  // Bar height
  const measureBar = () => {
    if (!isMobile.value || !bookListOpen.value) return 0

    const el = getControlsEl()
    return el ? Math.ceil(el.getBoundingClientRect().height) : 0
  }

  const syncBarHeight = () => {
    nextTick(() => {
      requestAnimationFrame(() => setBarHeight(measureBar()))
    })
  }

  const getBarHeight = () =>
    isMobile.value && bookListOpen.value ? mobileBarHeight.value || measureBar() : 0

  // Bar visibility
  const showBar = (holdMs = 0) => {
    mobileBarVisible.value = true

    if (holdMs) {
      forceBarUntil = Date.now() + holdMs
    }
  }

  const hideBar = () => {
    mobileBarVisible.value = false
    forceBarUntil = 0
  }

  const resetScrollAnchor = () => {
    lastScrollY = window.scrollY
  }

  const reset = () => {
    mobileBarVisible.value = true
    forceBarUntil = 0
    setBarHeight(0)
  }

  // Scroll behavior
  const updateVisibility = () => {
    ticking = false

    if (!isMobile.value || !bookListOpen.value) {
      resetScrollAnchor()
      return
    }

    const y = window.scrollY
    const delta = y - lastScrollY

    if (delta > HIDE_SCROLL_DELTA && y > getBarHeight() + HIDE_AFTER_BAR_OFFSET) {
      hideBar()
    } else if (y <= TOP_VISIBLE_Y || Date.now() < forceBarUntil || delta < SHOW_SCROLL_DELTA) {
      mobileBarVisible.value = true
    }

    lastScrollY = y
  }

  const onScroll = () => {
    if (ticking) return

    ticking = true
    requestAnimationFrame(updateVisibility)
  }

  // Watchers
  watch([bookListOpen, mobileBarVisible, isMobile], syncBarHeight)

  // Lifecycle
  onMounted(() => {
    window.addEventListener('scroll', onScroll, { passive: true })

    nextTick(() => {
      const el = getControlsEl()

      if (el) {
        resizeObserver = new ResizeObserver(syncBarHeight)
        resizeObserver.observe(el)
      }

      syncBarHeight()
    })
  })

  onBeforeUnmount(() => {
    window.removeEventListener('scroll', onScroll)
    resizeObserver?.disconnect()
  })

  return {
    mobileBarVisible,

    showBar,
    syncBarHeight,
    getBarHeight,
    cssContentGap,
    resetScrollAnchor,
    reset,
  }
}