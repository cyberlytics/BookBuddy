<script setup lang="ts">
import { coverUrl } from '@/data/books.ts'
import BookHeader from '@/components/bookHeader.vue'
import BookActions from '@/components/bookActions.vue'
import BookDetails from '@/components/bookDetails.vue'
import { type Book } from '@/services/mockApi.ts'

defineProps<{
  book?: Book
}>()
</script>

<template>
  <book-header :book="book" :owner="true"></book-header>

  <img v-if="book && book.isbn" :src="coverUrl(book.isbn)" :alt="book.title" loading="lazy" />
  <div v-else class="book-no-cover" />

  <BookDetails v-if="book && book.isbn" :isbn="book.isbn"></BookDetails>

  <BookActions v-if="book"></BookActions>
</template>

<style scoped></style>
