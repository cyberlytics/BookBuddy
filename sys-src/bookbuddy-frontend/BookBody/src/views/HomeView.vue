<script setup lang="ts">
import { computed } from 'vue'
import { categories } from '@/data/books'
import BookSection from '@/components/BookSection.vue'
import { bookMatchesFilters } from '@/composables/useBookFilter'
const totalBooks = categories.reduce((n, g) => n + g.books.length, 0)
const hasVisibleBooks = computed(() =>
  categories.some((g) => g.books.some((b) => bookMatchesFilters(b))),
)
</script>

<template>
  <template v-if="hasVisibleBooks">
    <BookSection v-for="g in categories" :key="g.id" :category="g" />
  </template>
  <div v-else class="section">
    <p>
      {{
        totalBooks === 0
          ? 'Noch keine Bücher vorhanden.'
          : 'Keine Bücher für diesen Filter gefunden.'
      }}
    </p>
  </div>
</template>
