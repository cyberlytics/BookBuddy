<script setup lang="ts">
import { computed } from 'vue'
import type { Genre } from '@/types'
import { selectedFilterOptions } from '@/composables/useSharedState'
import BookCard from './BookCard.vue'

const props = defineProps<{ genre: Genre }>()

const filteredBooks = computed(() =>
  selectedFilterOptions.value.length === 0
    ? props.genre.books
    : props.genre.books.filter(b => selectedFilterOptions.value.includes(b.owner)),
)
</script>

<template>
  <section class="section" :id="genre.id">
    <h2 class="section-title">{{ genre.name }}</h2>
    <div class="books" v-if="filteredBooks.length">
      <BookCard
        v-for="(book, i) in filteredBooks"
        :key="genre.id + '-' + i + '-' + book.isbn"
        :book="book"
      />
    </div>
    <div class="empty" v-else>Keine Bücher in dieser Auswahl.</div>
  </section>
</template>
