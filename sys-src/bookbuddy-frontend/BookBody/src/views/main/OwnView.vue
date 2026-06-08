<script setup lang="ts">
import { computed } from 'vue'
import BookSection from '@/components/BookSection.vue'
import { useBooks } from '@/composables/useBooks'
import { useFilteredGenres } from '@/composables/useBookFilters'
import { currentUser } from '@/composables/useCurrentUser'

const { filterGenres } = useBooks()

const myGenres = computed(() => filterGenres((book) => book.owner.id === currentUser.value.id))

const { visibleGenres, hasVisibleBooks } = useFilteredGenres(myGenres)
</script>

<template>
  <BookSection v-for="g in visibleGenres" :key="g.id" :genre="g" />
  <p v-if="!hasVisibleBooks" class="section">Keine eigenen Bücher vorhanden.</p>
</template>
