<script setup lang="ts">
import { computed } from 'vue'
import { genres } from '@/data/books'
import { selectedFilterOptions } from '@/composables/useSharedState'
import BookSection from '@/components/BookSection.vue'

const hasVisibleBooks = computed(() => {
  const active = selectedFilterOptions.value
  return genres.some(g =>
    g.books.some(b => active.length === 0 || active.includes(b.owner))
  )
})
</script>

<template>
  <template v-if="hasVisibleBooks">
    <BookSection v-for="g in genres" :key="g.id" :genre="g" />
  </template>
  <div v-else class="section empty-state">
    <p class="empty-msg">Keine Bücher gefunden.</p>
  </div>
</template>