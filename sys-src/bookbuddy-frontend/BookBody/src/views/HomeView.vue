<script setup lang="ts">
import { computed } from 'vue'
import { categories, markedIsbns } from '@/data/books'
import { selectedFilterOptions, markedFilter } from '@/composables/useSharedState'
import BookSection from '@/components/BookSection.vue'

const totalBooks = categories.reduce((n, g) => n + g.books.length, 0)

const hasVisibleBooks = computed(() => {
  const active = selectedFilterOptions.value
  return categories.some((g) =>
    g.books.some((b) => {
      const ownerOk = active.length === 0 || active.includes(b.owner)
      const markedOk = !markedFilter.value || markedIsbns.value.has(b.isbn)
      return ownerOk && markedOk
    }),
  )
})
</script>

<template>
  <template v-if="hasVisibleBooks">
    <BookSection v-for="g in categories" :key="g.id" :category="g" />
  </template>
  <div v-else class="section">
    <p>
      {{
        totalBooks === 0
          ? 'Noch keine Bücher vorhanden.'
          : 'Keine Bücher für diesen Filter gefunden.'
      }}
    </p>
  </div>
</template>
