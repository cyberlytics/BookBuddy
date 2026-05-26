<script setup lang="ts">
import { computed } from 'vue'
import type { Genre } from '@/types'
import { selectedFilterOptions } from '@/composables/useSharedState'
import BookCard from './BookCard.vue'

const props = defineProps<{ genre: Genre; ignoreFilters?: boolean }>()

const filteredBooks = computed(() =>
  props.ignoreFilters || selectedFilterOptions.value.length === 0
    ? props.genre.books
    : props.genre.books.filter(b => selectedFilterOptions.value.includes(b.owner)),
)
</script>
<template>
  <section v-if="filteredBooks.length" class="section" :id="genre.id">
    <h2 class="section-title">{{ genre.name }}</h2>
    <div class="books">
      <BookCard
        v-for="(book, i) in filteredBooks"
        :key="genre.id + '-' + i + '-' + book.isbn"
        :book="book"
      />
    </div>
  </section>
</template>