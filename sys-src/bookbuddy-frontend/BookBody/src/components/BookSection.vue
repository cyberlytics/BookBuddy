<script setup lang="ts">
import { computed } from 'vue'
import type { Category } from '@/types'
import { selectedFilterOptions, markedFilter } from '@/composables/useSharedState'
import BookCard from './BookCard.vue'
import { markedIsbns } from '@/data/books'

const props = defineProps<{ category: Category; ignoreOwnerFilter?: boolean }>()

const filteredBooks = computed(() =>
  props.category.books.filter((b) => {
    const ownerOk =
      props.ignoreOwnerFilter ||
      selectedFilterOptions.value.length === 0 ||
      selectedFilterOptions.value.includes(b.owner)
    const markedOk = !markedFilter.value || markedIsbns.value.has(b.isbn)
    return ownerOk && markedOk
  }),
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
