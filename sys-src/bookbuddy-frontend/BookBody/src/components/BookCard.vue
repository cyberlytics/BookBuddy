<script setup lang="ts">
import type { Book } from '@/types'
import { coverUrl } from '@/data/books'

defineProps<{ book: Book }>()
</script>

<template>
  <article class="book">
    <img v-if="book.isbn" :src="coverUrl(book.isbn)" :alt="book.title" loading="lazy" />
    <div v-else class="book-no-cover" />
    <div class="info">
      <div class="title">{{ book.title }}</div>
      <div class="owner">{{ book.owner }}</div>
    </div>
  </article>
</template>
