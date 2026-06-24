import { ref, onMounted, onBeforeUnmount, type Ref } from 'vue'

const MOBILE_PROBE_OFFSET = 90
const DESKTOP_PROBE_RATIO = 0.34

export function useScrollTracker(
  isMobile: Ref<boolean>,
  bookListOpen: Ref<boolean>,
  getBarHeight: () => number,
) {
  // State
  const activeCategory = ref<number | null>(null)

  // Helpers
  const getSections = () => [...document.querySelectorAll<HTMLElement>('.section[id]')]
  const getProbeY = () =>
    window.scrollY +
    (isMobile.value
      ? getBarHeight() + MOBILE_PROBE_OFFSET
      : window.innerHeight * DESKTOP_PROBE_RATIO)
  const getSectionTop = (section: HTMLElement) =>
    section.getBoundingClientRect().top + window.scrollY

  // Active category tracking
  const setActive = () => {
    if (isMobile.value && !bookListOpen.value) return

    const sections = getSections()
    const firstSection = sections[0]

    if (!firstSection) {
      activeCategory.value = null
      return
    }

    const probeY = getProbeY()
    let current = Number(firstSection.id)

    for (const section of sections) {
      if (getSectionTop(section) <= probeY) {
        current = Number(section.id)
      }
    }

    activeCategory.value = current
  }

  // Lifecycle
  onMounted(() => {
    window.addEventListener('scroll', setActive, { passive: true })
    window.addEventListener('resize', setActive)
  })

  onBeforeUnmount(() => {
    window.removeEventListener('scroll', setActive)
    window.removeEventListener('resize', setActive)
  })

  return {
    activeCategory,
    setActive,
  }
}
