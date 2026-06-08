<script setup lang="ts">
import BookDetails from '@/components/bookDetails.vue'
import type { User } from '@/services/mockApi.ts'

const currentUser: User = {
  name: 'Max',
  displayname: 'MaxMustermann',
}
</script>

<template>
  <BookDetails book-isbn="9780756404741" :user="currentUser"></BookDetails>
</template>

<style scoped></style>
