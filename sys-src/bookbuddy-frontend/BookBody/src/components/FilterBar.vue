<script setup lang="ts">
import { ref, computed, nextTick, watch, onMounted, onUnmounted } from 'vue'
import { filterOptions } from '@/data/books'
import {
  selectedFilterOptions,
  toggleFilterOption,
  clearFilters,
  markedFilter,
  toggleMarkedFilter,
} from '@/composables/useSharedState'

const props = withDefaults(defineProps<{ showOwnerFilters?: boolean }>(), {
  showOwnerFilters: true,
})
const scrollerRef = ref<HTMLElement | null>(null)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)
const hasAnyFilterSet = computed(() => selectedFilterOptions.value.length > 0 || markedFilter.value)

const updateOverflow = () => {
  const el = scrollerRef.value
  const max = el ? Math.max(0, el.scrollWidth - el.clientWidth) : 0
  canScrollLeft.value = !!el && el.scrollLeft > 3
  canScrollRight.value = !!el && max > 3 && el.scrollLeft < max - 3
}

const onMouseDown = (e: MouseEvent) => {
  const el = scrollerRef.value!
  let x = e.clientX,
    s = el.scrollLeft,
    dragged = false

  const onMove = (e: MouseEvent) => {
    if (!dragged && Math.abs(e.clientX - x) < 5) return
    dragged = true
    el.scrollLeft = s - (e.clientX - x)
  }

  const onUp = () => {
    window.removeEventListener('mousemove', onMove)
    window.removeEventListener('mouseup', onUp)
    if (dragged)
      el.addEventListener('click', (e) => e.stopPropagation(), { capture: true, once: true })
  }

  window.addEventListener('mousemove', onMove)
  window.addEventListener('mouseup', onUp)
}

watch(
  () => props.showOwnerFilters,
  () => {
    canScrollLeft.value = false
    canScrollRight.value = false
  },
)

watch(selectedFilterOptions, () => nextTick(updateOverflow), { deep: true })

onMounted(() => {
  nextTick(updateOverflow)
  const ro = new ResizeObserver(updateOverflow)
  if (scrollerRef.value) ro.observe(scrollerRef.value)
  onUnmounted(() => ro.disconnect())
})
</script>

<template>
  <div
    class="filters-scroll-fade"
    :class="{ 'can-scroll-left': canScrollLeft, 'can-scroll-right': canScrollRight }"
  >
    <div
      class="filters-scroller"
      ref="scrollerRef"
      @scroll.passive="updateOverflow"
      @mousedown="onMouseDown"
    >
      <!-- "Gemerkt" — always visible -->
      <div class="filter-group">
        <button :class="{ active: markedFilter }" @click="toggleMarkedFilter()">Gemerkt</button>
      </div>

      <!-- Owner filters — hidden on /mine -->
      <div v-if="showOwnerFilters" class="filter-group">
        <button
          v-for="f in filterOptions"
          :key="f"
          :class="{ active: selectedFilterOptions.includes(f) }"
          @click="toggleFilterOption(f)"
        >
          {{ f }}
        </button>
      </div>
    </div>
  </div>

  <button
    v-if="hasAnyFilterSet"
    class="reset-filters"
    type="button"
    aria-label="Alle Filter entfernen"
    @click="clearFilters"
  >
    <span class="reset-x" aria-hidden="true">×</span>
    <span>Alle Filter entfernen</span>
  </button>
</template>
