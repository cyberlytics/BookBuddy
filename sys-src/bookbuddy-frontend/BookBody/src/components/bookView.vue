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
  <div v-if="currentUser && book">
    <book-header :book="book" :currentUser="currentUser"></book-header>
      <img v-if="book.isbn" :src="coverUrl(book.isbn)" :alt="book.title" loading="lazy" />

      <BookDetails v-if="book && book.isbn" :isbn="book.isbn"></BookDetails>

      <BookActions v-if="book" :book="book" :currentUser="currentUser"></BookActions>
  </div>
  <div v-else>Daten laden ...</div>
</template>

<style scoped></style>
