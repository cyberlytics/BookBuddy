<script setup lang="ts">
import { computed } from 'vue'
import BookSection from '@/components/BookSection.vue'
import { useBooks } from '@/composables/useBooks'
import { useFilteredGenres } from '@/composables/useBookFilters'

const { genresWithBooks } = useBooks()
const { visibleGenres, hasVisibleBooks } = useFilteredGenres(genresWithBooks)

const isEmptyCatalog = computed(() => genresWithBooks.value.every((g) => g.books.length === 0))
</script>

<template>
  <template v-if="hasVisibleBooks">
    <BookSection v-for="g in visibleGenres" :key="g.id" :genre="g" />
  </template>

  <div v-else class="section">
    <p>
      {{
        isEmptyCatalog ? 'Noch keine Bücher vorhanden.' : 'Keine Bücher für diesen Filter gefunden.'
      }}
    </p>
  </div>
</template>