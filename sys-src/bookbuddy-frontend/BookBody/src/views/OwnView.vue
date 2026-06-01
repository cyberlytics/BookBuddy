<script setup lang="ts">
import { computed } from 'vue'
import { categories } from '@/data/books'
import BookSection from '@/components/BookSection.vue'
import type { Category } from '@/types'
import { currentUser } from '@/composables/useCurrentUser'

const myCategories = computed<Category[]>(() =>
  categories
    .map((g) => ({ ...g, books: g.books.filter((b) => b.owner === currentUser.value) }))
    .filter((g) => g.books.length > 0),
)
</script>

<template>
  <BookSection v-for="g in myCategories" :key="g.id" :category="g" :ignore-owner-filter="true" />
  <p v-if="!myCategories.length">Keine eigenen Bücher vorhanden.</p>
</template>
