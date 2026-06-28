<script setup lang="ts">
import AppOverlay from './AppOverlay.vue'
import type { Book, User } from '@/types'
import BookView from '@/components/BookView.vue'

defineProps<{
  book?: Book
  currentUser?: User
}>()
</script>

<template>
  <AppOverlay
    ><BookView v-if="book != null" :book="book" :currentUser="currentUser"></BookView
  ></AppOverlay>
</template>
