import { ref, nextTick, watch, onMounted, onBeforeUnmount, type Ref } from 'vue'

export function useMobileBar(isMobile: Ref<boolean>, layoutOpen: Ref<boolean>) {
  const mobileBarVisible = ref(true)
  const mobileBarHeight = ref(0)

  let lastScrollY = 0
  let forceBarUntil = 0
  let ticking = false
  let observer: ResizeObserver | null = null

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

  /** Force the bar visible, optionally pinned for `holdMs` against scroll-hide. */
  const showBar = (holdMs = 0): void => {
    mobileBarVisible.value = true
    if (holdMs) forceBarUntil = Date.now() + holdMs
  }

  /** Re-anchor the scroll baseline after a programmatic scroll (prevents a spurious hide). */
  const resetScrollAnchor = (): void => {
    lastScrollY = window.scrollY
  }

  /** Collapse to hidden/zero-height (closed or desktop state). */
  const reset = (): void => {
    mobileBarVisible.value = true
    forceBarUntil = 0
    setBarVar(0)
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

  const onScroll = (): void => {
    if (!ticking) {
      ticking = true
      requestAnimationFrame(tickBar)
    }
  }

  // Re-measure whenever layout state changes.
  watch([layoutOpen, mobileBarVisible, isMobile], syncBarHeight)

  onMounted(() => {
    window.addEventListener('scroll', onScroll, { passive: true })
    nextTick(() => {
      const el = document.querySelector('.mobile-controls')
      if (el && typeof ResizeObserver !== 'undefined') {
        observer = new ResizeObserver(syncBarHeight)
        observer.observe(el)
      }
      syncBarHeight()
    })
  })
  onBeforeUnmount(() => {
    window.removeEventListener('scroll', onScroll)
    observer?.disconnect()
  })

  return { mobileBarVisible, showBar, syncBarHeight, getBarHeight, cssContentGap, resetScrollAnchor, reset }
}