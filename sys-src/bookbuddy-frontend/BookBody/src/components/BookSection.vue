<script setup lang="ts">
import { computed } from 'vue'
import type { Category } from '@/types'
import BookCard from './BookCard.vue'
import { bookMatchesFilters } from '@/composables/useBookFilter'
const props = defineProps<{ category: Category; ignoreOwnerFilter?: boolean }>()
const filteredBooks = computed(() =>
  props.category.books.filter((b) => bookMatchesFilters(b, props.ignoreOwnerFilter)),
)
</script>

<template>
  <section v-if="filteredBooks.length" class="section" :id="category.id">
    <h2 class="section-title">{{ category.name }}</h2>
    <div class="books">
      <BookCard
        v-for="(book, i) in filteredBooks"
        :key="category.id + '-' + i + '-' + book.isbn"
        :book="book"
      />
    </div>
  </section>
</template>
