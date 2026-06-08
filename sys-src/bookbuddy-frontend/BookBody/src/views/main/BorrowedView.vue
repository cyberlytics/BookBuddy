<script setup lang="ts">
import BookSection from '@/components/BookSection.vue'
import { useBooks } from '@/composables/useBooks'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { currentUser } from '@/composables/useCurrentUser'

const { genresWithBooks } = useBooks()
const { visibleGenres, hasVisibleBooks } = useFilteredGenres(
  genresWithBooks,
  (book) => book.loanedTo?.id === currentUser.value.id,
)
</script>

<template>
  <BookSection v-for="g in visibleGenres" :key="g.id" :genre="g" />
  <p v-if="!hasVisibleBooks" class="section">Keine ausgeliehenen Bücher.</p>
</template>
