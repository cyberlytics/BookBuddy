<script setup lang="ts">
import type { Book } from '@/types'
import { openBookOverlay } from '@/composables/useOverlay.ts'

defineProps<{ book: Book }>()
</script>

<template>
  <article class="book" @click="openBookOverlay(book)">
    <img v-if="book.cover" :src="book.cover" :alt="book.title" loading="lazy" />
    <div v-else class="book-no-cover" />
    <div class="info">
      <div class="title">{{ book.title }}</div>
      <div class="owner">{{ book.owner.displayName || book.owner.username }}</div>
    </div>
  </article>
</template>
