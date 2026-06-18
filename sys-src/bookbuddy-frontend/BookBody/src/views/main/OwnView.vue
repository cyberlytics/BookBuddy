<script setup lang="ts">
import BookSection from '@/components/BookSection.vue'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { useBookStore } from '@/stores/books.ts'
import { onMounted } from 'vue'
import { useUserStore } from '@/stores/user.ts'

const bookStore = useBookStore()
const userStore = useUserStore()

const { visibleGenres, hasVisibleBooks } = useFilteredGenres(
  bookStore.genresWithBooks,
  userStore.users,
  (book) => book.owner.id === userStore.currentUser?.id,
)

onMounted(() => {
  bookStore.loadBooks()
  userStore.loadUsers()
})
</script>

<template>
  <BookSection v-for="g in visibleGenres" :key="g.id" :genre="g" />
  <p v-if="!hasVisibleBooks" class="section">Keine eigenen Bücher vorhanden.</p>
</template>
