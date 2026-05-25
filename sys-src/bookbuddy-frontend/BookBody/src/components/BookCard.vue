<script setup lang="ts">
import type { Book } from '@/types'
import { coverUrl } from '@/data/books'

defineProps<{ book: Book }>()
</script>

<template>
  <article class="book">
    <img :src="coverUrl(book.isbn)" :alt="book.title" loading="lazy" />
    <div class="info">
      <div class="title">{{ book.title }}</div>
      <div class="owner">{{ book.owner }}</div>
    </div>
  </article>
</template>
