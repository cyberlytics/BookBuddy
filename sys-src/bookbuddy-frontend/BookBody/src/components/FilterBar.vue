<script setup lang="ts">
import { ref, nextTick, watch, onMounted, onUnmounted } from 'vue'
import { filterOptions } from '@/data/books'
import { selectedFilterOptions, toggleFilterOption, clearFilters } from '@/composables/useSharedState'

withDefaults(defineProps<{ showFilters?: boolean }>(), { showFilters: true })

const scrollerRef = ref<HTMLElement | null>(null)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)

const updateOverflow = () => {
  const el = scrollerRef.value
  if (!el) {
    canScrollLeft.value = false
    canScrollRight.value = false
    return
  }
  const max = Math.max(0, el.scrollWidth - el.clientWidth)
  canScrollLeft.value = el.scrollLeft > 3
  canScrollRight.value = max > 3 && el.scrollLeft < max - 3
}

let ro: ResizeObserver | null = null

onMounted(() => {
  nextTick(updateOverflow)
  if (typeof ResizeObserver !== 'undefined' && scrollerRef.value) {
    ro = new ResizeObserver(updateOverflow)
    ro.observe(scrollerRef.value)
  }
})

onUnmounted(() => ro?.disconnect())

watch(selectedFilterOptions, () => nextTick(updateOverflow), { deep: true })
</script>

<template>
  <!--
    .filter-bar-collapse uses grid-template-rows: 1fr → 0fr to animate
    height to zero without a layout shift. The inner .filters-inner
    must have overflow:hidden (set in main.css) for the trick to work.
  -->
  <div class="filter-bar-collapse" :class="{ collapsed: !showFilters }">
    <div class="filters-inner">
      <div
        class="filters-scroll-fade"
        :class="{ 'can-scroll-left': canScrollLeft, 'can-scroll-right': canScrollRight }"
      >
        <div
          class="filters-scroller"
          ref="scrollerRef"
          @scroll.passive="updateOverflow"
        >
          <button
            v-for="f in filterOptions"
            :key="f"
            :class="{ active: selectedFilterOptions.includes(f) }"
            @click="toggleFilterOption(f)"
          >{{ f }}</button>
        </div>
      </div>

      <button
        v-if="selectedFilterOptions.length"
        class="reset-filters"
        type="button"
        aria-label="Alle Filter entfernen"
        @click="clearFilters"
      >
        <span class="reset-x" aria-hidden="true">×</span>
        <span>Alle Filter entfernen</span>
      </button>
    </div>
  </div>
</template>