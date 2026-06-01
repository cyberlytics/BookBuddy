import { ref, onMounted, onBeforeUnmount, type Ref } from 'vue'
import { categories } from '@/data/books'
import { selectedFilterOptions } from './useSharedState'

export function useScrollTracker(
  isMobile: Ref<boolean>,
  layoutOpen: Ref<boolean>,
  getBarHeight: () => number,
) {
  const activeCategory = ref(categories[0].id)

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

  onMounted(() => {
    window.addEventListener('scroll', setActive, { passive: true })
    window.addEventListener('resize', setActive)
  })
  onBeforeUnmount(() => {
    window.removeEventListener('scroll', setActive)
    window.removeEventListener('resize', setActive)
  })

  return { activeCategory, setActive }
}