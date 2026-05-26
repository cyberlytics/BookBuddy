<script setup lang="ts">
import { computed } from 'vue'
import { genres } from '@/data/books'
import BookSection from '@/components/BookSection.vue'
import type { Genre } from '@/types'

// TODO: replace with authenticated user once auth is wired up
const ME = 'Lea'

const myGenres = computed<Genre[]>(() =>
  genres
    .map(g => ({ ...g, books: g.books.filter(b => b.owner === ME) }))
    .filter(g => g.books.length > 0)
)
</script>

<template>
  <BookSection
    v-for="g in myGenres"
    :key="g.id"
    :genre="g"
    :ignore-owner-filter="true"
  />
  <p v-if="!myGenres.length">Keine eigenen Bücher vorhanden.</p>
</template>