<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { bookUrl } from '@/data/books.ts'

const props = defineProps<{ isbn: string }>()
const bookDetails = ref()
const loadingBookDetails = ref(true)

// Load book detail
async function loadBookDetails() {
  loadingBookDetails.value = true
  await fetch(bookUrl(props.isbn))
    .then((response) => {
      if (!response.ok) {
        throw new Error('Netzwerkantwort war nicht ok')
      }
      return response.json()
    })
    .then((data) => {
      bookDetails.value = data.records[data.items[0].fromRecord]
      console.log(bookDetails.value)
    })
    .catch((error) => {
      console.error('Fehler beim Abrufen der Daten:', error)
    })
    .finally(() => {
      loadingBookDetails.value = false
    })
}

// Load data on mount
onMounted(() => {
  loadBookDetails()
})
</script>

<template>
  <div v-if="loadingBookDetails">Lade Buchdetails ...</div>
  <div>Serie</div>
  <div>{{ bookDetails?.details?.details?.series[0] }}</div>
  <div>Klappentext</div>
  <div>{{ bookDetails?.details?.details?.description }}</div>
  <div>Datum</div>
  <div>{{ bookDetails?.publishDates[0] }}</div>
  <div>Subtitle</div>
  <div>{{ bookDetails?.data?.subtitle }}</div>
  <div>Autor</div>
  <div>{{ bookDetails?.data?.authors[0]?.name }}</div>
  <div>Seitenanzahl</div>
  <div>{{ bookDetails?.data?.number_of_pages }}</div>
  <div>Zitat</div>
  <div>{{ bookDetails?.data?.excerpts[0]?.text }}</div>
</template>

<style scoped></style>
