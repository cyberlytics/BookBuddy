<script setup lang="ts">
import { computed, watchEffect } from 'vue'
import BookSection from '@/components/BookSection.vue'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { useUserStore } from '@/stores/user.ts'
import { useBookStore } from '@/stores/books.ts'
import { storeToRefs } from 'pinia'

const userStore = useUserStore()
const bookStore = useBookStore()
const { users } = storeToRefs(userStore)
const { genresWithBooks } = storeToRefs(bookStore)

//TOOD: schauen, dass reaktiv auf ändernung reagiert
const { visibleGenres, hasVisibleBooks } = useFilteredGenres(genresWithBooks, users)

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
