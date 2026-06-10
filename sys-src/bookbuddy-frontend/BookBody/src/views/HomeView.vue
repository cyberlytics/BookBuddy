<script setup lang="ts">
import { BookApi, type BooksBookidLoanDeleteRequest } from '@/generated-api'
import { onMounted, ref } from 'vue'

const data = ref()
async function example() {
  console.log('🚀 Testing  SDK...')
  const api = new BookApi()

  try {
    data.value = await api.booksGet()
    console.log(data)
  } catch (error) {
    console.error(error)
  }
}

onMounted(example)
</script>

<template>{{ data }}</template>

<style scoped></style>
