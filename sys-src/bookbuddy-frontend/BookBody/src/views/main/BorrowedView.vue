<script setup lang="ts">
import BookSection from '@/components/BookSection.vue'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { useUserStore } from '@/stores/user.ts'
import { useBookStore } from '@/stores/books.ts'
import { storeToRefs } from 'pinia'

const userStore = useUserStore()
const bookStore = useBookStore()
const { users, currentUser } = storeToRefs(userStore)
const { genresWithBooks } = storeToRefs(bookStore)
//TOOD: schauen, dass reaktiv auf ändernung reagiert
const { visibleGenres, hasVisibleBooks } = useFilteredGenres(
  genresWithBooks,
  users,
  (book) => book.loanedTo?.id === currentUser.value?.id,
)
</script>

<template>
  <BookSection v-for="g in visibleGenres" :key="g.id" :genre="g" />
  <p v-if="!hasVisibleBooks" class="section">Keine ausgeliehenen Bücher.</p>
</template>
