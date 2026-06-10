<script setup lang="ts">
import { onMounted } from 'vue'
import { useBookStore } from '@/stores/books.ts'

const bookStore = useBookStore()

onMounted(() => {
  bookStore.loadBooks()
})
</script>

<template>{{ bookStore.books }}</template>

<style scoped></style>
