<script setup lang="ts">
import type { GroupedBooks } from '@/types'
import BookCard from './BookCard.vue'

defineProps<{ genre: GroupedBooks }>()
</script>

<template>
  <section v-if="genre.books.length" class="section" :id="String(genre.id)">
    <h2 class="section-title">{{ genre.name }}</h2>
    <div class="books">
      <BookCard v-for="book in genre.books" :key="book.id" :book="book" />
    </div>
  </section>
</template>
