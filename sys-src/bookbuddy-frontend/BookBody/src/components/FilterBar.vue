<script setup lang="ts">
import { ref, computed, nextTick, watch, onMounted, onUnmounted } from 'vue'
import { filterOptions } from '@/data/books'
import {
  selectedFilterOptions, toggleFilterOption, clearFilters,
  markedFilter, toggleMarkedFilter,
} from '@/composables/useSharedState'

withDefaults(defineProps<{ showOwnerFilters?: boolean }>(), { showOwnerFilters: true })

const scrollerRef   = ref<HTMLElement | null>(null)
const canScrollLeft  = ref(false)
const canScrollRight = ref(false)

const updateOverflow = (): void => {
  const el = scrollerRef.value
  if (!el) { canScrollLeft.value = false; canScrollRight.value = false; return }
  const max = Math.max(0, el.scrollWidth - el.clientWidth)
  canScrollLeft.value  = el.scrollLeft > 3
  canScrollRight.value = max > 3 && el.scrollLeft < max - 3
}

const hasAnyFilter = computed(() => selectedFilterOptions.value.length > 0 || markedFilter.value)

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
  <div class="filters-inner">
    <div
      class="filters-scroll-fade"
      :class="{ 'can-scroll-left': canScrollLeft, 'can-scroll-right': canScrollRight }"
    >
      <div class="filters-scroller" ref="scrollerRef" @scroll.passive="updateOverflow">

        <!-- "Gemerkt" — always visible -->
        <div class="filter-group">
          <button :class="{ active: markedFilter }" @click="toggleMarkedFilter()">
            Gemerkt
          </button>
        </div>

        <!-- Owner filters — hidden on /mine -->
        <div v-if="showOwnerFilters" class="filter-group">
          <button
            v-for="f in filterOptions"
            :key="f"
            :class="{ active: selectedFilterOptions.includes(f) }"
            @click="toggleFilterOption(f)"
          >{{ f }}</button>
        </div>

      </div>
    </div>

    <button
      v-if="hasAnyFilter"
      class="reset-filters"
      type="button"
      aria-label="Alle Filter entfernen"
      @click="clearFilters"
    >
      <span class="reset-x" aria-hidden="true">×</span>
      <span>Alle Filter entfernen</span>
    </button>
  </div>
</template>