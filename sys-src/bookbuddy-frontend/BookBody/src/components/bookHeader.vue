<script setup lang="ts">
import type { Book } from '@/services/mockApi.ts'

defineProps<{
  book?: Book
  owner: boolean
}>()
//TODO: bearbeiten oder löschen wenn owner und schon was da
//TODO: dazufügen wenn owner und noch nichts da
</script>

<template>
  <div>Titel</div>
  <div>{{ book?.title }}</div>
  <div>Isbn</div>
  <div>{{ book?.isbn }}</div>
</template>

<style scoped></style>
