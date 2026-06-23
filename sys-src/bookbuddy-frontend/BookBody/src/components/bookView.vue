<script setup lang="ts">
import { coverUrl } from '@/data/books.ts'
import BookHeader from '@/components/bookHeader.vue'
import BookActions from '@/components/bookActions.vue'
import BookDetails from '@/components/bookDetails.vue'
import { type Book, type User } from '@/services/mockApi.ts'

defineProps<{
  book: Book
  currentUser?: User
}>()
</script>

<template>
  <div v-if="currentUser && book" class="book-layout-wrapper">
    <img v-if="book.isbn" :src="coverUrl(book.isbn)" :alt="book.title" loading="lazy" />
    <div class="layout-column">
      <h2>{{ book.title }}</h2>
      <book-header  v-if="book.owner?.name == currentUser.name" :book="book" class="profile-section"></book-header>
      <BookDetails v-if="book && book.isbn" :isbn="book.isbn" class="profile-section"></BookDetails>
      <BookActions
        v-if="book"
        :book="book"
        :currentUser="currentUser"
        class="profile-section"
      ></BookActions>
    </div>
  </div>
  <div v-else>Daten laden ...</div>
</template>

<style scoped>
.book-layout-wrapper {
  display: flex;
  flex-direction: row;
  gap: 30px;
  align-items: flex-start;
  flex-wrap: wrap;
}

.profile-section {
  padding: 24px 0;
  border-bottom: 1.2px solid var(--color);

  display: flex;
  flex-direction: column;
}

.profile-section:last-child {
  border-bottom: none;
}
</style>
