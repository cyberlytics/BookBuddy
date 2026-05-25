<script setup lang="ts">
import { genres } from '@/data/books'
import BookSection from '@/components/BookSection.vue'
</script>

<template>
  <BookSection v-for="g in genres" :key="g.id" :genre="g" />
</template>
