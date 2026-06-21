
<script setup lang="ts">
import { ref, nextTick, watch, onMounted, onBeforeUnmount } from 'vue'
import { useBookFilters } from '@/composables/useBookFilters'
import { useUserStore } from '@/stores/user.ts'
import { storeToRefs } from 'pinia'

const SCROLL_EDGE = 3
const DRAG_THRESHOLD = 5

const props = withDefaults(
  defineProps<{
    showOwnerFilters?: boolean
  }>(), {
  showOwnerFilters: true,
})

const userStore = useUserStore()
const { users } = storeToRefs(userStore)

const {
  selectedOwnerIds,
  bookmarkedOnly,
  toggleOwner,
  clearFilters,
  toggleBookmarkedOnly,
  ownerOptions,
  hasActiveFilters,
} = useBookFilters(users)

// Scroll state
const scrollerRef = ref<HTMLElement | null>(null)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)

let resizeObserver: ResizeObserver | null = null

// Helpers
const ownerLabel = (owner: { displayName: string | null; username: string }) =>
  owner.displayName || owner.username

const updateOverflow = () => {
  const el = scrollerRef.value

  if (!el) {
    canScrollLeft.value = false
    canScrollRight.value = false
    return
  }

  const maxScrollLeft = el.scrollWidth - el.clientWidth

  canScrollLeft.value = el.scrollLeft > SCROLL_EDGE
  canScrollRight.value = el.scrollLeft < maxScrollLeft - SCROLL_EDGE
}

const updateOverflowLater = () => {
  nextTick(updateOverflow)
}

// Drag scrolling
const onMouseDown = (e: MouseEvent) => {
  if (e.button !== 0) return

  const el = e.currentTarget as HTMLElement
  const startX = e.clientX
  const startScrollLeft = el.scrollLeft

  let dragged = false

  const onMove = (e: MouseEvent) => {
    const distance = e.clientX - startX

    if (!dragged && Math.abs(distance) < DRAG_THRESHOLD) return

    dragged = true
    el.scrollLeft = startScrollLeft - distance
  }

  const onUp = () => {
    window.removeEventListener('mousemove', onMove)
    window.removeEventListener('mouseup', onUp)

    // Prevent a button click after dragging the filter row.
    if (dragged) {
      el.addEventListener('click', (e) => e.stopPropagation(), {
        capture: true,
        once: true,
      })
    }
  }

  window.addEventListener('mousemove', onMove)
  window.addEventListener('mouseup', onUp)
}

// Watchers
watch(
  () => props.showOwnerFilters,
  () => {
    canScrollLeft.value = false
    canScrollRight.value = false
    updateOverflowLater()
  },
)

watch([selectedOwnerIds], updateOverflowLater, { deep: true })

// Lifecycle
onMounted(() => {
  updateOverflowLater()

  if (scrollerRef.value) {
    resizeObserver = new ResizeObserver(updateOverflow)
    resizeObserver.observe(scrollerRef.value)
  }
})

onBeforeUnmount(() => {
  resizeObserver?.disconnect()
})
</script>

<template>
  <div
    class="filters-scroll-fade"
    :class="{ 'can-scroll-left': canScrollLeft, 'can-scroll-right': canScrollRight }"
  >
    <div
      ref="scrollerRef"
      class="filters-scroller"
      @scroll.passive="updateOverflow"
      @mousedown="onMouseDown"
    >
      <div class="filter-group">
        <button type="button" :class="{ active: bookmarkedOnly }" @click="toggleBookmarkedOnly()">
          Gemerkt
        </button>
      </div>

      <div v-if="showOwnerFilters" class="filter-group">
        <button
          v-for="owner in ownerOptions"
          :key="owner.id"
          type="button"
          :class="{ active: selectedOwnerIds.includes(owner.id) }"
          @click="toggleOwner(owner.id)"
        >
          {{ ownerLabel(owner) }}
        </button>
      </div>
    </div>
  </div>

  <button v-if="hasActiveFilters" class="reset-filters" type="button" @click="clearFilters">
    <span class="reset-x" aria-hidden="true">×</span>
    <span>Alle Filter entfernen</span>
  </button>
</template>

