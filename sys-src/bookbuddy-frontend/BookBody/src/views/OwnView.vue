<script setup lang="ts">
import { computed } from 'vue'
import { genres } from '@/data/books'
import BookSection from '@/components/BookSection.vue'
import type { Genre } from '@/types'

// TODO: replace 'Lea' with the authenticated user's name once auth is wired up.
const ME = 'Lea'

const myGenres = computed<Genre[]>(() =>
  genres
    .map(g => ({ ...g, books: g.books.filter(b => b.owner === ME) }))
    .filter(g => g.books.length > 0),
)
</script>

<template>
  <BookSection v-for="g in myGenres" :key="g.id" :genre="g" :ignore-filters="true"/>
  <div v-if="!myGenres.length" class="empty">Keine eigenen Bücher vorhanden.</div>
</template>
