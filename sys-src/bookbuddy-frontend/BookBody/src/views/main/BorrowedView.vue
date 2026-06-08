<script setup lang="ts">
import { computed } from 'vue'
import BookSection from '@/components/BookSection.vue'
import { useBooks } from '@/composables/useBooks'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { currentUser } from '@/composables/useCurrentUser'

const { filterGenres } = useBooks()

const borrowedGenres = computed(() =>
  filterGenres((book) => book.loanedTo?.id === currentUser.value.id),
)

const { visibleGenres, hasVisibleBooks } = useFilteredGenres(borrowedGenres)
</script>

<template>
  <BookSection v-for="g in visibleGenres" :key="g.id" :genre="g" />
  <p v-if="!hasVisibleBooks" class="section">Keine ausgeliehenen Bücher.</p>
</template>
