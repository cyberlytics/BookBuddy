<script setup lang="ts">
import { computed, onMounted } from 'vue'
import BookSection from '@/components/BookSection.vue'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { useBookStore } from '@/stores/books.ts'
import { useUserStore } from '@/stores/user.ts'

const bookStore = useBookStore()
const userStore = useUserStore()

const { visibleGenres, hasVisibleBooks } = useFilteredGenres(
  bookStore.genresWithBooks,
  userStore.users,
)

const isEmptyCatalog = computed(() => bookStore.genresWithBooks.every((g) => g.books.length === 0))

onMounted(() => {
  bookStore.loadBooks()
  userStore.loadUsers()
})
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
